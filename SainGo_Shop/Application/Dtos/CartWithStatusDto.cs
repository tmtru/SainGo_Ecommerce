using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos
{
    public class CartWithStatusDto
    {
        public string Id { get; set; } = null!;
        public string UserId { get; set; } = null!;
        public string? StoreId { get; set; }

        public List<CartItemStatusDto> Items { get; set; } = new();
    }
}
