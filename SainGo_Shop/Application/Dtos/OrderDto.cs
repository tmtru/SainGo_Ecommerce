using Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos
{
    public class OrderDto
    {
        public string Id { get; set; }
        public string OrderNumber { get; set; }
        public string CustomerId { get; set; }
        public string StatusId { get; set; }
        public List<OrderItemDto> OrderItems { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime CreatedAt { get; set; }
		public decimal? DeliveryFee { get; set; }
		public decimal? ServiceFee { get; set; }

        public string? CouponCode { get; set; }
		public decimal? DiscountAmount { get; set; }
		public decimal? TaxAmount { get; set; }
		public string? PaymentMethod { get; set; }
		public UserAddress? DeliveryAddress { get; set; }
	}

}
