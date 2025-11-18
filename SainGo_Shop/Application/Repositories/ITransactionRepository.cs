using Domain.Entities.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Repositories
{
	public interface ITransactionRepository
	{
		Task<TransactionD> CreateAsync(TransactionD transaction);
		Task<TransactionD?> GetByIdAsync(string id);
		Task<List<TransactionD>> GetByOrderIdAsync(string orderId);
		Task<bool> UpdateStatusAsync(string transactionId, string status, string? message = null, DateTime? paidAt = null, string? responseData = null);
	}
}
