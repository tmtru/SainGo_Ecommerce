using Application.Repositories;
using AutoMapper;
using Domain.Entities.Order;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
	public class TransactionRepository : ITransactionRepository
	{
		private readonly SaingomartContext _context;
		private readonly IMapper _mapper;

		public TransactionRepository(SaingomartContext context, IMapper mapper)
		{
			_context = context;
			_mapper = mapper;
		}

		public async Task<TransactionD> CreateAsync(TransactionD transaction)
		{
			var entity = _mapper.Map<Infrastructure.Models.Transaction>(transaction);
			entity.Id = Guid.NewGuid().ToString();
			entity.CreatedAt = DateTime.UtcNow;

			await _context.Transactions.AddAsync(entity);
			return _mapper.Map<TransactionD>(entity);
		}

		public async Task<TransactionD?> GetByIdAsync(string id)
		{
			var entity = await _context.Transactions
				.AsNoTracking()
				.FirstOrDefaultAsync(t => t.Id == id);

			return entity == null ? null : _mapper.Map<TransactionD>(entity);
		}

		public async Task<List<TransactionD>> GetByOrderIdAsync(string orderId)
		{
			var entities = await _context.Transactions
				.AsNoTracking()
				.Where(t => t.OrderId == orderId)
				.ToListAsync();

			return _mapper.Map<List<TransactionD>>(entities);
		}

		public async Task<bool> UpdateStatusAsync(string transactionId, string status, string? message = null, DateTime? paidAt = null, string? responseData = null)
		{
			var entity = await _context.Transactions.FirstOrDefaultAsync(t => t.Id == transactionId);
			if (entity == null) return false;

			entity.Status = status;
			entity.Message = message ?? entity.Message;
			entity.PaidAt = paidAt ?? entity.PaidAt;
			entity.ResponseData = responseData ?? entity.ResponseData;
			return true;
		}
	}
}
