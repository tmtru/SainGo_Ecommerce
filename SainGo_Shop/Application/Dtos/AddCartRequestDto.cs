using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos
{
    public class AddCartRequestDto
    {
        public string ProductId { get; set; }
        public int Quantity { get; set; }
        public string? ProductVariantId { get; set; }
    }
}
