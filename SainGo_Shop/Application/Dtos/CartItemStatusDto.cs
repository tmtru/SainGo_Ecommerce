using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos
{
    public class CartItemStatusDto
    {
        public string Id { get; set; }
        public string CartId { get; set; } = null!;
        public string ProductId { get; set; } = null!;
        public string? ProductVariantId { get; set; }
        public string? ProductName { get; set; }
        public string? ProductImage { get; set; }

        public string? ProductVariantName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public int StockAvailable { get; set; }

        public string Status { get; set; } // "available", "out_of_stock", "not_enough_stock"
        public string Message { get; set; } // Cho UX: “Chỉ còn 2 sản phẩm”, “Hết hàng”, ...

        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
