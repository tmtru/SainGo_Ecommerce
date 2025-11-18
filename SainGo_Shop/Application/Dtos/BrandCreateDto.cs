using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos
{
	public class BrandCreateDto
	{
		public string Name { get; set; } = null!;
		public string Slug { get; set; } = null!;
		public string? Description { get; set; }
		public string? LogoUrl { get; set; }
		public string? Website { get; set; }
		public string? ContactInfo { get; set; }
		public bool? IsActive { get; set; } = true;
	}
}
