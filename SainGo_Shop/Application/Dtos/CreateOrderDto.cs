using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos
{
    public class CreateOrderDto
    {
        public string? DeliveryAddressId { get; set; }
        public string? PaymentMethod { get; set; }
        public string? DeliveryNote { get; set; }

        public string? CouponCode { get; set; }
		public decimal Subtotal { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal TotalAmount { get; set; }

        public List<CreateOrderItemDto> OrderItems { get; set; } = new();
    }
}
