using System;
using System.Collections.Generic;

namespace Infrastructure.Models;

public partial class Inventory
{
    public string Id { get; set; } = null!;

    public string? ProductId { get; set; }

    public string? ProductVariantId { get; set; }

    public DateOnly? ExpiredDate { get; set; }

    public string StoreId { get; set; } = null!;

    public int Quantity { get; set; }

    public int? ReservedQuantity { get; set; }

    public int? AvailableQuantity { get; set; }

    public DateTime? LastRestockedAt { get; set; }

    public DateTime? LastSoldAt { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Product? Product { get; set; }

    public virtual Productvariant? ProductVariant { get; set; }

    public virtual Store Store { get; set; } = null!;
}
