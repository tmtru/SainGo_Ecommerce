using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos
{
	public class UpdateProductVariantDto
	{
		public string? Id { get; set; }               
		public string Name { get; set; } = null!;
		public string Sku { get; set; } = null!;
		public decimal PriceAdjustment { get; set; }
		public string AttributeName { get; set; } = null!;
		public string AttributeValue { get; set; } = null!;
		public bool? IsActive { get; set; }          
		public int? InitialStock { get; set; }      
	}

}
