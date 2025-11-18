
using Domain.Entities.Product;
using Domain.Entities.Store;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Inventory
{
	public class Inventory
	{
		public string Id { get; set; } = null!;

		public string? ProductId { get; set; }

		public string? ProductVariantId { get; set; }

		public string StoreId { get; set; } = null!;

		public int Quantity { get; set; }

		public int? ReservedQuantity { get; set; }

		public int? AvailableQuantity { get; set; }

		public DateTime? LastRestockedAt { get; set; }

		public DateTime? LastSoldAt { get; set; }

		public DateTime? CreatedAt { get; set; }

		public DateTime? UpdatedAt { get; set; }

		//public virtual ICollection<Inventorymovement> Inventorymovements { get; set; } = new List<Inventorymovement>();

		public virtual Product.Product? Product { get; set; }

		public virtual ProductVariant? ProductVariant { get; set; }

		public virtual Store.Store Store { get; set; } = null!;
	}
}
