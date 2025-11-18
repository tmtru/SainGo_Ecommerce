using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos
{
	public class ApplyCouponDto
	{
		public string Code { get; set; } = null!;
		public decimal OrderAmount { get; set; }
	}

}
