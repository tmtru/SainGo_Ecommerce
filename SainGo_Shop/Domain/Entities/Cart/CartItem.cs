using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Cart
{
    public class CartItem
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string CartId { get; set; } = null!;
        public string ProductId { get; set; } = null!;
        public string? ProductVariantId { get; set; }
        public string? ProductName { get; set; }
        public string? ProductImage { get; set; }
        public int StockQuantity { get; set; } // Số lượng tồn kho của sản phẩm 
        public string? ProductVariantName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public int StockAvailable { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }


    }
}
