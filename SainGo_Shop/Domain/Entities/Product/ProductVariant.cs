using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Product
{
    public class ProductVariant
    {
        public string Id { get; set; } = null!;
        public string ProductId { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? Sku { get; set; }
        public decimal PriceAdjustment { get; set; }
        public int? StockQuantity { get; set; }
        public string? AttributeName { get; set; }
        public string? AttributeValue { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsActive { get; set; }
        public int DisplayOrder { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
    }
}
