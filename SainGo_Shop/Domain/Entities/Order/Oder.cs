using Domain.Entities.Product;
using Domain.Entities.Users;
using Domain.Modals.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Order
{
	public class Order
	{
		public string Id { get; set; } = Guid.NewGuid().ToString();

		public string OrderNumber { get; set; } = null!;

		public string CustomerId { get; set; } = null!;

		public string StoreId { get; set; } = null!;

		public string StatusId { get; set; } = null!;

		public string? DeliveryType { get; set; }

		public string? DeliveryAddressId { get; set; }

		public string? DeliveryAddressText { get; set; }

		public string? DeliveryPhone { get; set; }

		public string? DeliveryNote { get; set; }

		public DateTime? RequestedDeliveryTime { get; set; }

		public DateTime? EstimatedDeliveryTime { get; set; }

		public DateTime? ActualDeliveryTime { get; set; }

		public decimal Subtotal { get; set; }

		public decimal? DeliveryFee { get; set; }

		public decimal? ServiceFee { get; set; }
		
		public string? CouponCode { get; set; }
		public decimal? DiscountAmount { get; set; }

		public decimal? TaxAmount { get; set; }

		public decimal TotalAmount { get; set; }

		public string? PaymentMethod { get; set; }

		public string? PaymentStatus { get; set; }

		public DateTime? PaidAt { get; set; }

		public string? SpecialInstructions { get; set; }

		public string? CancellationReason { get; set; }

		public DateTime? CreatedAt { get; set; }

		public DateTime? UpdatedAt { get; set; }

		public DateTime? DeletedAt { get; set; }

		public UserAddress? DeliveryAddress { get; set; }

		public List<OrderItem> Orderitems { get; set; } = new List<OrderItem>();

	}

}
