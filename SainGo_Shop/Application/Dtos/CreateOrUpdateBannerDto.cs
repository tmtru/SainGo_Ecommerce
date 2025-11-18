using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos
{
	public class CreateOrUpdateBannerDto
	{
		public string? Id { get; set; } // null = create

		public string Title { get; set; } = null!;
		public string ImageUrl { get; set; } = null!;
		public string? LinkUrl { get; set; }
		public string Position { get; set; } = null!;
		public int? DisplayOrder { get; set; }
		public DateTime StartDate { get; set; }
		public DateTime EndDate { get; set; }
		public bool? IsActive { get; set; }
	}
}
