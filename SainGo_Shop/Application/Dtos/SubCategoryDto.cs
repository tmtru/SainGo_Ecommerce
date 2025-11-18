using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos
{
	public class SubCategoryDto
	{
		public string? Id { get; set; } // Nếu null → là tạo mới

		public string MainCategoryId { get; set; } = null!;
		public string Name { get; set; } = null!;
		public string Slug { get; set; } = null!;
		public string? Description { get; set; }
		public string? ImageUrl { get; set; }
		public int? DisplayOrder { get; set; }
		public bool? IsActive { get; set; }
	}
}
