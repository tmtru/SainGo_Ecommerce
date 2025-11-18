using Application.Common.Pagination;
using Application.Dtos;
using Application.Repositories;
using AutoMapper;
using Infrastructure.Data;
using Infrastructure.Services.Pagination;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Order = Domain.Entities.Order.Order;
namespace Infrastructure.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly SaingomartContext _context;
        private readonly IMapper _mapper;

        public OrderRepository(SaingomartContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<Order> GetByIdAsync(string orderId)
        {
            var entity = await _context.Orders
                .Include(o => o.Orderitems)
                .Include(o => o.Status)
                .Include(o => o.DeliveryAddress)
                .FirstOrDefaultAsync(o => o.Id == orderId && o.DeletedAt == null)
                ;

            return entity != null ? _mapper.Map<Order>(entity) : null;
        }

        public async Task<List<Order>> GetByCustomerIdAsync(string customerId)
        {
            var entities = await _context.Orders
                .Include(o => o.Orderitems)
                .Include(o => o.Status)
                .Include(o => o.DeliveryAddress)
                .Where(o => o.CustomerId == customerId && o.DeletedAt == null)
                                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            return _mapper.Map<List<Order>>(entities);
        }

        public async Task<List<Order>> GetPendingExpiredOrdersAsync(DateTime expiredBefore)
        {
            var entities = await _context.Orders
                .Where(o => o.PaymentStatus != "Paid" && o.CreatedAt < expiredBefore && o.DeletedAt == null)
                .ToListAsync();

            return _mapper.Map<List<Order>>(entities);
        }

        public async Task AddAsync(Order order)
        {
            var entity = _mapper.Map<Infrastructure.Models.Order>(order);
            await _context.Orders.AddAsync(entity);
        }

        public void Update(Order order)
        {
            var entity = _mapper.Map<Infrastructure.Models.Order>(order);
            _context.Orders.Update(entity);
        }

        public async Task DeleteAsync(string orderId)
        {
            var entity = await _context.Orders.FirstOrDefaultAsync(o => o.Id == orderId);
            if (entity != null)
            {
                entity.DeletedAt = DateTime.UtcNow;
                _context.Orders.Update(entity);
            }
        }

        public async Task<List<Order>> GetUnpaidExpiredOrdersAsync(DateTime expiredBefore)
        {
            var query = await _context.Orders
                .Include(o => o.Orderitems)
                .Include(o => o.Status)
                .Include(o => o.DeliveryAddress)
                .Where(o => o.StatusId == "pending" && o.PaymentStatus != "paid" && o.CreatedAt <= expiredBefore && o.DeletedAt == null && o.PaymentMethod != "cash")
                .ToListAsync();

            return _mapper.Map<List<Order>>(query);
        }

        public async Task UpdateAsync(Order order)
        {
            var existing = await _context.Orders
                .Include(o => o.Orderitems)
                .FirstOrDefaultAsync(o => o.Id == order.Id);

            if (existing == null)
                throw new InvalidOperationException("Không tìm thấy đơn hàng để cập nhật.");

            _mapper.Map(order, existing);
            existing.UpdatedAt = DateTime.UtcNow;
        }
        public async Task<List<Order>> GetAllAsync()
        {
            var entities = await _context.Orders
                .Include(o => o.Orderitems)
                .Include(o => o.Status)
                .Include(o => o.DeliveryAddress)
                .Where(o => o.DeletedAt == null)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            return _mapper.Map<List<Order>>(entities);
        }
        public async Task<bool> UpdateStatusAsync(string orderId, string statusId)
        {
            var order = await _context.Orders
                .Include(o => o.Status)
                .FirstOrDefaultAsync(o => o.Id == orderId && o.DeletedAt == null);
            if (order == null)
            {
                return false;
            }
            var status = await _context.Orderstatuses.FindAsync(statusId);
            if (status == null)
            {
                return false;
            }
            order.Status = status;
            order.UpdatedAt = DateTime.UtcNow;
            _context.Orders.Update(order);
            await _context.SaveChangesAsync();
            return true;

        }

        public async Task<List<Domain.Entities.Order.OrderStatus>> GetAllStatusAsync()
        {
            var statuses = await _context.Orderstatuses
                .Where(s => s.DeletedAt == null)
                .ToListAsync();
            return _mapper.Map<List<Domain.Entities.Order.OrderStatus>>(statuses);
        }
        public async Task<PagingResult<Order>> GetFilteredOrdersForAdminAsync(OrderFilterDto request)
        {
            var query = _context.Orders
                .AsNoTracking()
                .Include(o => o.Orderitems)
                .Include(o => o.Status)
                .Include(o => o.Customer)
                .Where(o => o.DeletedAt == null);

            if (!string.IsNullOrWhiteSpace(request.Keyword))
            {
                query = query.Where(o =>
                    o.OrderNumber.Contains(request.Keyword) ||
                    o.Customer.FullName.Contains(request.Keyword) ||
                    o.Customer.Phone.Contains(request.Keyword));
            }

            if (!string.IsNullOrWhiteSpace(request.StatusId))
            {
                query = query.Where(o => o.StatusId == request.StatusId);
            }

            if (!string.IsNullOrWhiteSpace(request.StoreId))
            {
                query = query.Where(o => o.StoreId == request.StoreId);
            }

            if (request.FromDate.HasValue)
            {
                query = query.Where(o => o.CreatedAt >= request.FromDate.Value);
            }

            if (request.ToDate.HasValue)
            {
                query = query.Where(o => o.CreatedAt <= request.ToDate.Value);
            }

            if (request.MinTotalAmount.HasValue)
            {
                query = query.Where(o => o.TotalAmount >= request.MinTotalAmount.Value);
            }

            if (request.MaxTotalAmount.HasValue)
            {
                query = query.Where(o => o.TotalAmount <= request.MaxTotalAmount.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.SortBy))
            {
                bool desc = request.SortDesc;
                query = request.SortBy.ToLower() switch
                {
                    "totalamount" => desc
                        ? query.OrderByDescending(o => o.TotalAmount)
                        : query.OrderBy(o => o.TotalAmount),
                    "createdat" => desc
                        ? query.OrderByDescending(o => o.CreatedAt)
                        : query.OrderBy(o => o.CreatedAt),
                    "orderNumber" => desc
                        ? query.OrderByDescending(o => o.OrderNumber)
                        : query.OrderBy(o => o.OrderNumber),
                    _ => query.OrderByDescending(o => o.UpdatedAt)
                };
            }
            else
            {
                query = query.OrderByDescending(o => o.UpdatedAt);
            }

            var pagedEntities = await query.ToPagingResultAsync(request.PageNumber, request.PageSize);
            var mappedItems = pagedEntities.Items.Select(entity =>
            {
                var domainModel = _mapper.Map<Order>(entity);

                return domainModel;
            }).ToList();
            var result = new PagingResult<Order>(
                mappedItems,
                pagedEntities.TotalItems,
                pagedEntities.CurrentPage,
                pagedEntities.PageSize
            );

            return result;
        }



    }
}