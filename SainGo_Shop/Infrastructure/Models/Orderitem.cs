using System;
using System.Collections.Generic;

namespace Infrastructure.Models;

public partial class Orderitem
{
    public string Id { get; set; } = null!;

    public string OrderId { get; set; } = null!;

    public string ProductId { get; set; } = null!;

    public string? ProductVariantId { get; set; }

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal TotalPrice { get; set; }

    public string ProductName { get; set; } = null!;

    public string? ProductSku { get; set; }

    public string? VariantName { get; set; }

    public string? SpecialInstructions { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }

    public virtual Order Order { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;

    public virtual Productvariant? ProductVariant { get; set; }
}
