using System;
using System.Collections.Generic;

namespace Infrastructure.Models;

public partial class Couponapplicability
{
    public string Id { get; set; } = null!;

    public string CouponId { get; set; } = null!;

    public string ApplicableItemId { get; set; } = null!;

    public string ItemType { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public virtual Coupon Coupon { get; set; } = null!;
}
