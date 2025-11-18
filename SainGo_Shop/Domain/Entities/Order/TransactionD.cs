using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Order
{
	public class TransactionD
	{
		public string Id { get; set; } = Guid.NewGuid().ToString();
		public string OrderId { get; set; } = null!;
		public string? Gateway { get; set; }
		public string? TransactionCode { get; set; }
		public decimal Amount { get; set; }
		public string? Status { get; set; }
		public string? Message { get; set; }
		public string? ResponseData { get; set; }
		public DateTime? CreatedAt { get; set; }
		public DateTime? PaidAt { get; set; }
		public virtual Order Order { get; set; } = null!;
	}
}
