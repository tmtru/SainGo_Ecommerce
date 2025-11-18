using Domain.Modals.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Coupon
{
	public class UserCoupon
	{
		public string Id { get; set; } = null!;

		public string UserId { get; set; } = null!;

		public string CouponId { get; set; } = null!;

		public int? UsageCount { get; set; }

		public DateTime? LastUsedAt { get; set; }

		public DateTime? CreatedAt { get; set; }

		public DateTime? UpdatedAt { get; set; }

		public Coupon Coupon { get; set; } = null!;

		public User User { get; set; } = null!;
	}
}
