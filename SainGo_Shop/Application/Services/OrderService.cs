using Application.Common.CustomException;
using Application.Common.Pagination;
using Application.Common.UnitOfWork;
using Application.Dtos;
using Application.Dtos.Common;
using Application.Repositories;
using Application.Repository;
using Application.Services.Common;
using Application.Services.OrderServices;
using Domain.Entities.Order;
using Infrastructure.Services.OrderServices.ShippingService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
	public class OrderService : IOrderService
	{
		private readonly IOrderRepository _orderRepository;

		private readonly IProductRepository _productRepository;
		private readonly IInventoryRepository _inventoryRepository;
		private readonly ICartRepository _cartRepository;
		private readonly IUnitOfWork _unitOfWork;
		private readonly IShippingProvider _shippingService;
		private readonly IUserAddressService _userAddressService;
		private readonly IUserRepository _userRepository;
		private readonly IEmailService _emailService;
		private readonly ICouponService _couponService;


		public OrderService(
			IOrderRepository orderRepository,
			IProductRepository productRepository,
			IInventoryRepository inventoryRepository,
			ICartRepository cartRepository,
			IUnitOfWork unitOfWork,
			IShippingProvider shippingService,
			IUserAddressService userAddressService,
			IUserRepository userRepository,
			IEmailService emailService,
			ICouponService couponService
			)
		{

			_orderRepository = orderRepository;
			_productRepository = productRepository;
			_inventoryRepository = inventoryRepository;
			_cartRepository = cartRepository;
			_unitOfWork = unitOfWork;
			_shippingService = shippingService;
			_userAddressService = userAddressService;
			_userRepository = userRepository;
			_emailService = emailService;
			_couponService = couponService;
		}
		private string GenerateOrderNumber()
		{
			var datePart = DateTime.UtcNow.ToString("yyyyMMdd");
			var randomPart = Guid.NewGuid().ToString("N")[..5].ToUpper(); // Lấy 5 ký tự đầu
			return $"ORD-{datePart}-{randomPart}";
		}

		public async Task<Order> CreateOrderAsync(Order order)
		{
			if (order == null || order.Orderitems == null || order.Orderitems.Count == 0)
				throw new AppException("Đơn hàng không hợp lệ.", 400);

			if (string.IsNullOrWhiteSpace(order.CustomerId))
				throw new AppException("Thiếu thông tin người dùng.", 400);

			if (string.IsNullOrWhiteSpace(order.DeliveryAddressText) && string.IsNullOrWhiteSpace(order.DeliveryAddressId))
				throw new AppException("Chưa chọn địa chỉ giao hàng.", 400);

			if (string.IsNullOrWhiteSpace(order.PaymentMethod))
				throw new AppException("Chưa chọn phương thức thanh toán.", 400);

			await _unitOfWork.BeginTransactionAsync();

			try
			{
				order.Subtotal = 0;
				foreach (var item in order.Orderitems)
				{
					bool enoughStock = await _inventoryRepository.ReserveStockAsync(item.ProductId, item.ProductVariantId, item.Quantity);
					if (!enoughStock)
						throw new AppException($"Không đủ tồn kho cho sản phẩm {item.ProductName}", 400);

					var product = await _productRepository.GetByIdAsync(item.ProductId);
					if (product == null)
						throw new AppException($"Không tìm thấy sản phẩm: {item.ProductId}", 404);

					decimal unitPrice = product.SalePrice ?? product.BasePrice;

					if (!string.IsNullOrWhiteSpace(item.ProductVariantId))
					{
						var variant = await _productRepository.GetProductVariantByIdAsync(item.ProductVariantId);
						if (variant == null || variant.ProductId != item.ProductId)
							throw new AppException($"Biến thể không hợp lệ cho sản phẩm {item.ProductId}", 400);

						unitPrice += variant.PriceAdjustment;
						item.VariantName = variant.Name;
						item.ProductSku = variant.Sku;
					}

					item.UnitPrice = unitPrice;
					item.TotalPrice = unitPrice * item.Quantity;
					order.Subtotal += item.TotalPrice;
				}


				if (string.IsNullOrWhiteSpace(order.DeliveryAddressId))
					throw new AppException("Không thể tính phí giao hàng.", 400);

				var address = await _userAddressService.GetAddressByIdAsync(order.DeliveryAddressId);
				if (address == null)
					throw new AppException("Không tìm thấy địa chỉ giao hàng.", 404);

				var request = new GhnCalculateShippingRequest
				{
					ToDistrictId = int.Parse(address.District),
					ToWardCode = address.Ward,
					ServiceId = 53320,
					Length = 20,
					Width = 20,
					Height = 10,
					Weight = 500,
					InsuranceValue = 100000
				};

				order.DeliveryFee = await _shippingService.CalculateShippingFeeAsync(request);
				order.EstimatedDeliveryTime = await _shippingService.CalculateDeliveryTimeAsync(request);

				// Finalize
				if (!string.IsNullOrEmpty(order.CouponCode))
				{
					var discount = await _couponService.ApplyCouponAsync(order.CouponCode, order.Subtotal, order.CustomerId);
					order.DiscountAmount = discount;
				}
				else
				{
					order.DiscountAmount = 0;
				}

				order.TotalAmount = order.Subtotal + (order.DeliveryFee ?? 0) + (order.ServiceFee ?? 0) - (order.DiscountAmount ?? 0) + (order.TaxAmount ?? 0);
				order.CreatedAt = DateTime.UtcNow;
				order.UpdatedAt = DateTime.UtcNow;
				order.PaidAt = null;
				order.OrderNumber = GenerateOrderNumber();
				order.StatusId = "pending";
				order.PaymentStatus = "pending";
				order.StoreId ??= "586381d0-4996-11f0-89a7-088fc305c6a8";

				await _orderRepository.AddAsync(order);

				if (order.PaymentMethod == "cash")
				{
					await _cartRepository.ClearCartAsync(order.CustomerId);
					await SendOrderConfirmationEmailAsync(order);
				}

				await _unitOfWork.SaveChangesAsync();
				await _unitOfWork.CommitAsync();

				return order;
			}
			catch
			{
				await _unitOfWork.RollbackAsync();
				throw;
			}
		}


		private async Task SendOrderConfirmationEmailAsync(Order order)
		{

			if (string.IsNullOrWhiteSpace(order.CustomerId))
				return;
			var customer = await _userRepository.GetByIdAsync(order.CustomerId);
			var body = $@"
						<p>Xin chào {customer.UserName ?? "khách hàng"},</p>
						<p>Đơn hàng <strong>#{order.OrderNumber}</strong> của bạn đã được xác nhận.</p>
						<p><strong>Tổng tiền:</strong> {order.TotalAmount:N0}₫</p>
						<p>Phương thức thanh toán: {order.PaymentMethod}</p>
						<p>Trạng thái thanh toán: {order.PaymentStatus}</p>
						<br/>
						<p>Cảm ơn bạn đã mua sắm tại <strong>SainGoMart</strong>.</p>
			";

			await _emailService.SendEmailAsync(
				to: customer.Email,
				subject: $"Xác nhận đơn hàng #{order.OrderNumber}",
				body: body,
				isHtml: true
			);
		}
		public async Task ConfirmOrderPaymentAsync(string orderId, bool isManual = false)
		{
			await _unitOfWork.BeginTransactionAsync();

			try
			{
				var order = await _orderRepository.GetByIdAsync(orderId);
				if (order == null)
					throw new AppException("Không tìm thấy đơn hàng.", 404);

				if (order.PaymentStatus == "paid")
					return;

				if (isManual && order.PaymentMethod != "cash")
					throw new AppException("Chỉ đơn thanh toán tiền mặt mới được xác nhận thủ công.", 400);

				order.PaymentStatus = "paid";
				order.PaidAt = DateTime.UtcNow;
				order.StatusId = "confirmed";

				await _cartRepository.ClearCartAsync(order.CustomerId);
				await SendOrderConfirmationEmailAsync(order);

				await _unitOfWork.SaveChangesAsync();
				await _unitOfWork.CommitAsync();
			}
			catch
			{
				await _unitOfWork.RollbackAsync();
				throw;
			}
		}




		public async Task CancelOrderAsync(string orderId, string reason)
		{
			var order = await _orderRepository.GetByIdAsync(orderId);
			if (order == null)
				throw new AppException("Đơn hàng không tồn tại.", 404);

			order.CancellationReason = reason;
			order.StatusId = "cancelled";
			order.UpdatedAt = DateTime.UtcNow;

			await _orderRepository.UpdateAsync(order);
			await _unitOfWork.SaveChangesAsync();
		}

		public async Task<List<Order>> GetUnpaidExpiredOrdersAsync(DateTime expiredBefore)
		{
			return await _orderRepository.GetUnpaidExpiredOrdersAsync(expiredBefore);
		}

		public async Task<bool> RollbackExpiredUnpaidOrdersAsync(DateTime expiredBefore)
		{
			var orders = await _orderRepository.GetUnpaidExpiredOrdersAsync(expiredBefore);

			foreach (var order in orders)
			{
				foreach (var item in order.Orderitems)
				{
					await _inventoryRepository.RestoreStockAsync(
						item.ProductId,
						item.ProductVariantId,
						item.Quantity
					);
				}

				order.DeletedAt = DateTime.UtcNow;
				order.StatusId = "expired";
				await _orderRepository.UpdateAsync(order);
			}

			await _unitOfWork.SaveChangesAsync();
			return true;
		}
		public async Task<OrderDto?> GetByIdAsync(string orderId)
		{
			var order = await _orderRepository.GetByIdAsync(orderId);
			return order == null ? null : MapToOrderDto(order);
		}

		public async Task<List<OrderDto>> GetOrdersByCustomerIdAsync(string customerId)
		{
			var orders = await _orderRepository.GetByCustomerIdAsync(customerId);
			return orders.Select(MapToOrderDto).ToList();
		}

		public async Task<List<OrderDto>> GetAllOrdersAsync()
		{
			var orders = await _orderRepository.GetAllAsync();
			return orders.Select(MapToOrderDto).ToList();
		}

		private OrderDto MapToOrderDto(Order order)
		{
			return new OrderDto
			{
				Id = order.Id,
				OrderNumber = order.OrderNumber,
                StatusId = order.StatusId,
				CustomerId = order.CustomerId,
				TotalAmount = order.TotalAmount,
				CreatedAt = order.CreatedAt ?? DateTime.UtcNow,
				DeliveryAddress = order.DeliveryAddress,
				DeliveryFee = order.DeliveryFee,
				DiscountAmount = order.DiscountAmount,
				TaxAmount = order.TaxAmount,
				ServiceFee = order.ServiceFee,
				PaymentMethod = order.PaymentMethod,

				OrderItems = order.Orderitems?.Select(item => new OrderItemDto
				{
					ProductId = item.ProductId,
					ProductName = item.ProductName,
					Quantity = item.Quantity,
					UnitPrice = item.UnitPrice
				}).ToList() ?? new List<OrderItemDto>()

			};
		}

        public async Task<bool> UpdateOrderStatusAsync(string orderId, string newStatusId)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                var order = await _orderRepository.GetByIdAsync(orderId);
                if (order == null)
                    throw new AppException("Không tìm thấy đơn hàng.", 404);

                var currentStatus = order.StatusId;

                if (currentStatus == "cancelled" || currentStatus == "expired" || currentStatus == "delivered")
                    throw new AppException($"Không thể cập nhật trạng thái đơn hàng đã ở trạng thái '{currentStatus}'.", 400);

                if (newStatusId == "confirmed" && currentStatus == "pending")
                {
                    foreach (var item in order.Orderitems)
                    {
                        bool success = await _inventoryRepository.ConfirmStockAsync(item.ProductId, item.ProductVariantId, item.Quantity);
                        if (!success)
                            throw new AppException($"Không đủ tồn kho cho sản phẩm {item.ProductName}.", 400);
                    }
                }

                if (newStatusId == "cancelled")
                {
                    if (currentStatus == "confirmed")
                        throw new AppException("Không thể huỷ đơn đã xác nhận.", 400);

                    foreach (var item in order.Orderitems)
                    {
                        await _inventoryRepository.RestoreStockAsync(item.ProductId, item.ProductVariantId, item.Quantity);
                    }

                    order.CancellationReason ??= "Hệ thống cập nhật huỷ đơn";
                }

                if (newStatusId == "expired" && currentStatus != "pending")
                    throw new AppException("Chỉ đơn hàng chưa xác nhận mới có thể hết hạn.", 400);

                order.StatusId = newStatusId;
                order.UpdatedAt = DateTime.UtcNow;

                await _orderRepository.UpdateAsync(order);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                return true;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }



        public async Task<List<OrderStatus>> GetAllOrderStatusesAsync()
        {
            var statuses = await _orderRepository.GetAllStatusAsync();
            if (statuses == null || statuses.Count == 0)
                throw new AppException("Không tìm thấy trạng thái đơn hàng.", 404);
            return statuses;
        }
        public async Task<PagingResult<OrderDto>> GetFilteredOrdersForAdminAsync(OrderFilterDto filter)
        {
            if (filter.PageNumber <= 0 || filter.PageSize <= 0)
                throw new AppException("Thông tin phân trang không hợp lệ.", 400);

            var pagedResult = await _orderRepository.GetFilteredOrdersForAdminAsync(filter);

            var dtoItems = pagedResult.Items.Select(MapToOrderDto).ToList();

            return new PagingResult<OrderDto>(
                dtoItems,
                pagedResult.TotalItems,
                pagedResult.CurrentPage,
                pagedResult.PageSize
            );
        }


    }
}
