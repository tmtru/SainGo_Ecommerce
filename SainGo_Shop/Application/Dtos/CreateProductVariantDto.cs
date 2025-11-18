using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos
{
	public class CreateProductVariantDto
	{
		public string Name { get; set; } = null!;
		public string? Sku { get; set; }
		public decimal PriceAdjustment { get; set; }
		public int? InitialStock { get; set; }

		public string? AttributeName { get; set; }
		public string? AttributeValue { get; set; }
	}

}
