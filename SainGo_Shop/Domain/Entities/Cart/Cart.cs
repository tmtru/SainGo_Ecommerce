using Domain.Modals.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Cart
{
    public class Cart
    {
        public string Id { get; set; } = null!;
        public string UserId { get; set; } = null!;
        public string? StoreId { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }

        public List<CartItem> Items { get; set; } = new(); // đơn giản hóa mối quan hệ

    }
}
