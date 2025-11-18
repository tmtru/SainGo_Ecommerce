using Application.Common.Pagination;
using Application.Dtos;
using Domain.Entities.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Repositories
{
	public interface IOrderRepository
	{
		Task<Order?> GetByIdAsync(string id);
		Task<List<Order>> GetByCustomerIdAsync(string customerId);
		Task<List<Order>> GetUnpaidExpiredOrdersAsync(DateTime expiredBefore);
		Task AddAsync(Order order);
		Task UpdateAsync(Order order);
		Task DeleteAsync(string orderId);
        Task<List<Order>> GetAllAsync();
		Task<bool> UpdateStatusAsync(string orderId, string statusId);

		Task<List<OrderStatus>> GetAllStatusAsync();

		Task<PagingResult<Order>> GetFilteredOrdersForAdminAsync(OrderFilterDto request);
    }
}
