using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos
{
	public class AddInventoryDto
	{
		public string ProductId { get; set; } = null!;
		public string? ProductVariantId { get; set; }
		public int Quantity { get; set; }
	}
}
