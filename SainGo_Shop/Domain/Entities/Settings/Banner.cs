using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Settings
{
	public class Banner
	{
		public string Id { get; set; } = Guid.NewGuid().ToString();

		public string Title { get; set; } = null!;

		public string ImageUrl { get; set; } = null!;

		public string? LinkUrl { get; set; }

		public string Position { get; set; } = null!;

		public int? DisplayOrder { get; set; }

		public DateTime StartDate { get; set; }

		public DateTime EndDate { get; set; }

		public bool? IsActive { get; set; }

		public DateTime? CreatedAt { get; set; }

		public DateTime? UpdatedAt { get; set; }

		public DateTime? DeletedAt { get; set; }
	}
}
