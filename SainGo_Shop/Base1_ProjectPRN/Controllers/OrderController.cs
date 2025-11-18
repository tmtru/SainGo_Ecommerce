using Application.Common.CustomException;
using Application.Common.Pagination;
using Application.Dtos;
using Application.Dtos.Common;
using Application.Services;
using Domain.Entities.Order;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace SainGoMart.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        private string? GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier);


        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto input)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Ok(new ApiResponse<object>(false, "Không xác định được người dùng", null, 401));

            try
            {
                var order = new Order
                {
                    CustomerId = userId,
                    DeliveryAddressId = input.DeliveryAddressId,
                    PaymentMethod = input.PaymentMethod,
                    PaymentStatus = "pending",
                    DeliveryNote = input.DeliveryNote,
                    Subtotal = input.Subtotal,
                    CouponCode = input.CouponCode,
					DiscountAmount = input.DiscountAmount,
                    TotalAmount = input.TotalAmount,
                    CreatedAt = DateTime.UtcNow,
                    StatusId = "pending",
                    Orderitems = input.OrderItems.Select(x => new OrderItem
                    {
                        ProductId = x.ProductId,
                        ProductVariantId = x.ProductVariantId,
                        Quantity = x.Quantity,
                        UnitPrice = x.UnitPrice,
                        TotalPrice = x.Quantity * x.UnitPrice,
                        ProductName = x.ProductName,
                        CreatedAt = DateTime.UtcNow
                    }).ToList()
                };

                var result = await _orderService.CreateOrderAsync(order);
                return Ok(new ApiResponse<Order>(true, "Đặt hàng thành công", result, 200));
            }
            catch (Exception ex)
            {
                return Ok(new ApiResponse<object>(false, $"Đặt hàng thất bại: {ex.Message}", null, 400));
            }
        }


        [HttpPost("{orderId}/cancel")]
        public async Task<IActionResult> CancelOrder(string orderId, [FromQuery] string reason)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Ok(new ApiResponse<object>(false, "Không xác định được người dùng", null, 401));

            try
            {
                await _orderService.CancelOrderAsync(orderId, reason);
                return Ok(new ApiResponse<object>(true, "Hủy đơn hàng thành công", null, 200));
            }
            catch (Exception ex)
            {
                return BadRequest(new ApiResponse<object>(false, ex.Message, null, 400));
            }
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetMyOrders()
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Ok(new ApiResponse<object>(false, "Không xác định được người dùng", null, 401));

            var orders = await _orderService.GetOrdersByCustomerIdAsync(userId);
            return Ok(new ApiResponse<List<OrderDto>>(true, "Lấy đơn hàng thành công", orders, 200));
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("admin/all")]
        public async Task<IActionResult> GetAllOrders()
        {
            var orders = await _orderService.GetAllOrdersAsync();
            return Ok(new ApiResponse<List<OrderDto>>(true, "Lấy toàn bộ đơn hàng thành công", orders, 200));
        }

        [HttpGet("{orderId}")]
        public async Task<IActionResult> GetOrderById(string orderId)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Ok(new ApiResponse<object>(false, "Không xác định được người dùng", null, 401));

            var order = await _orderService.GetByIdAsync(orderId);
            if (order == null)
                return NotFound(new ApiResponse<object>(false, "Không tìm thấy đơn hàng", null, 404));

            if (order.CustomerId != userId && !User.IsInRole("Admin"))
                return Forbid();

            return Ok(new ApiResponse<OrderDto>(true, "Lấy chi tiết đơn hàng thành công", order, 200));
        }
		[HttpPost("{orderId}/confirm")]
		public async Task<IActionResult> ConfirmOrderPayment(string orderId, [FromQuery] bool isManual = false)
		{
			try
			{
				await _orderService.ConfirmOrderPaymentAsync(orderId, isManual);
				return Ok(new ApiResponse<object>(true, "Xác nhận thanh toán thành công", null, 200));
			}
			catch (AppException ex)
			{
				return BadRequest(new ApiResponse<object>(false, ex.Message, null, ex.StatusCode));
			}
			catch (Exception ex)
			{
				return StatusCode(500, new ApiResponse<object>(false, "Lỗi máy chủ: " + ex.Message, null, 500));
			}
		}

		[Authorize(Roles = "Admin")]
        [HttpPost("admin/rollback-expired")]
        public async Task<IActionResult> RollbackExpiredOrders()
        {
            var expiredBefore = DateTime.UtcNow.AddMinutes(-15);
            var success = await _orderService.RollbackExpiredUnpaidOrdersAsync(expiredBefore);

            return Ok(new ApiResponse<object>(
                success,
                success ? "Rollback đơn hàng hết hạn thành công." : "Không có đơn hàng hết hạn.",
                null,
                200
            ));
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("admin/order_statuses")]
        public async Task<IActionResult> GetAllOrderStatuses()
        {
            var statuses = await _orderService.GetAllOrderStatusesAsync();
            if (statuses == null || !statuses.Any())
            {
                return Ok(new ApiResponse<object>(false, "Không tìm thấy trạng thái đơn hàng", null, 404));
            }
            return Ok(new ApiResponse<List<OrderStatus>>(true, "Lấy danh sách trạng thái đơn hàng thành công", statuses, 200));
        }
        [Authorize(Roles = "Admin")]
        [HttpPost("admin/change_order_statuses")]
        public async Task<IActionResult> ChangeOrderStatus([FromBody] ChangeOrderStatusRequest s)
        {
            var updated = await _orderService.UpdateOrderStatusAsync(s.OrderId, s.StatusId);
            if (updated == null)
            {
                return NotFound(new ApiResponse<object>(false, "Không tìm thấy đơn hàng để cập nhật trạng thái", null, 404));
            }
            return Ok(new ApiResponse<bool>(true, "Cập nhật trạng thái đơn hàng thành công", updated, 200));
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("admin/filter")]
        public async Task<IActionResult> GetFilteredOrdersForAdmin([FromBody] OrderFilterDto filter)
        {
            try
            {
                var result = await _orderService.GetFilteredOrdersForAdminAsync(filter);
                return Ok(new ApiResponse<PagingResult<OrderDto>>(true, "Lấy danh sách đơn hàng thành công", result, 200));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<object>(false, "Lỗi khi lấy danh sách đơn hàng: " + ex.Message, null, 500));
            }
        }

    }
}
