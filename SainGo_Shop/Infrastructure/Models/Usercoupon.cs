using System;
using System.Collections.Generic;

namespace Infrastructure.Models;

public partial class Usercoupon
{
    public string Id { get; set; } = null!;

    public string UserId { get; set; } = null!;

    public string CouponId { get; set; } = null!;

    public int? UsageCount { get; set; }

    public DateTime? LastUsedAt { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Coupon Coupon { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
