using Application.Common.Pagination;
using Application.Dtos;
using Domain.Entities.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
	public interface IOrderService
	{

		Task<Order> CreateOrderAsync(Order order);

		Task CancelOrderAsync(string orderId, string reason);

		Task<List<Order>> GetUnpaidExpiredOrdersAsync(DateTime expiredBefore);

		Task<bool> RollbackExpiredUnpaidOrdersAsync(DateTime expiredBefore);

        Task<OrderDto?> GetByIdAsync(string orderId);
        Task<List<OrderDto>> GetOrdersByCustomerIdAsync(string customerId);
        Task<List<OrderDto>> GetAllOrdersAsync();
		Task ConfirmOrderPaymentAsync(string orderId, bool isManual = false);

        Task<bool> UpdateOrderStatusAsync(string orderId, string statusId);
        Task<List<OrderStatus>> GetAllOrderStatusesAsync();
        Task<PagingResult<OrderDto>> GetFilteredOrdersForAdminAsync(OrderFilterDto request);

    }
}
