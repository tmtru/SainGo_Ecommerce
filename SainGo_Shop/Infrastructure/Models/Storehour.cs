using System;
using System.Collections.Generic;

namespace Infrastructure.Models;

public partial class Storehour
{
    public string Id { get; set; } = null!;

    public string StoreId { get; set; } = null!;

    public sbyte DayOfWeek { get; set; }

    public TimeOnly? OpeningTime { get; set; }

    public TimeOnly? ClosingTime { get; set; }

    public bool? IsClosed { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }

    public virtual Store Store { get; set; } = null!;
}
