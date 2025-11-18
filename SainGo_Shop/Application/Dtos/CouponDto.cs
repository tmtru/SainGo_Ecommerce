using Domain.Entities.Coupon.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos
{
	public class CouponDto
	{
		public string? Id { get; set; } // null => tạo mới
		public string Code { get; set; } = null!;
		public string Name { get; set; } = null!;
		public string? Description { get; set; }

		public CouponType Type { get; set; }
		public decimal Value { get; set; }

		public decimal? MinOrderAmount { get; set; }
		public decimal? MaxDiscountAmount { get; set; }

		public int? UsageLimit { get; set; }
		public int? PerUserLimit { get; set; }

		public CouponApplicableTo ApplicableTo { get; set; }

		public DateTime StartDate { get; set; }
		public DateTime EndDate { get; set; }

		public bool IsActive { get; set; }
	}

}
