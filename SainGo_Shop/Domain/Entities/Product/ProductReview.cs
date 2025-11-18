using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Product
{
    public class ProductReview
    {
        public string Id { get; set; } = null!;
        public string ProductId { get; set; } = null!;
        public string CustomerId { get; set; } = null!;
        public string? OrderId { get; set; }

        public byte Rating { get; set; }  // Dùng byte thay vì sbyte cho an toàn và rõ ràng

        public string? Title { get; set; }
        public string? Comment { get; set; }
        public string? ImageUrls { get; set; }
        public bool IsVerifiedPurchase { get; set; }

        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
    }
}
