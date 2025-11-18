using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Order
{
	public class OrderStatus
	{
		public string Id { get; set; } = Guid.NewGuid().ToString();

		public string Name { get; set; } = null!;

		public string? Description { get; set; }

		public string? Color { get; set; }

		public DateTime? CreatedAt { get; set; }

		public DateTime? UpdatedAt { get; set; }

		public DateTime? DeletedAt { get; set; }

		public List<Order> Orders { get; set; } = new List<Order>();
	}
}
