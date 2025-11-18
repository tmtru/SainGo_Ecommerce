using System;
using System.Collections.Generic;

namespace Infrastructure.Models;

public partial class Productreview
{
    public string Id { get; set; } = null!;

    public string ProductId { get; set; } = null!;

    public string CustomerId { get; set; } = null!;

    public string? OrderId { get; set; }

    public sbyte Rating { get; set; }

    public string? Title { get; set; }

    public string? Comment { get; set; }

    public string? ImageUrls { get; set; }

    public bool? IsVerifiedPurchase { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }

    public virtual User Customer { get; set; } = null!;

    public virtual Order? Order { get; set; }

    public virtual Product Product { get; set; } = null!;
}
