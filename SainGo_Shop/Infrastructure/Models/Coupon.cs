using System;
using System.Collections.Generic;

namespace Infrastructure.Models;

public partial class Coupon
{
    public string Id { get; set; } = null!;

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public string Type { get; set; } = null!;

    public decimal Value { get; set; }

    public decimal? MinOrderAmount { get; set; }

    public decimal? MaxDiscountAmount { get; set; }

    public int? UsageLimit { get; set; }

    public int? UsedCount { get; set; }

    public int? PerUserLimit { get; set; }

    public string ApplicableTo { get; set; } = null!;

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }

    public virtual ICollection<Couponapplicability> Couponapplicabilities { get; set; } = new List<Couponapplicability>();

    public virtual ICollection<Usercoupon> Usercoupons { get; set; } = new List<Usercoupon>();
}
