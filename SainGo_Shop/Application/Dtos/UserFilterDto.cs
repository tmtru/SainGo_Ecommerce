using Application.Common.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos
{
	public class UserFilterDto : PagingRequest
	{
		public string? Keyword { get; set; }
		public string? RoleId { get; set; }
		public bool? IsActive { get; set; }

		public string? SortBy { get; set; }
		public bool SortDesc { get; set; } = false;
	}

}
