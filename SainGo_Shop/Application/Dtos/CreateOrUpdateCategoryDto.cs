using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos
{
	public class CreateOrUpdateCategoryDto
	{
		public string? Id { get; set; } // Nếu null → là tạo mới

		public string Name { get; set; } = null!;
		public string Slug { get; set; } = null!;
		public string? Description { get; set; }
		public string? ImageUrl { get; set; }
		public string? IconUrl { get; set; }
		public int? DisplayOrder { get; set; }

		public bool? IsActive { get; set; }

		public List<string> productSubCategoryIds { get; set; }
	}
}
