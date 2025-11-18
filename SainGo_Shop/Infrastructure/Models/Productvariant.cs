using System;
using System.Collections.Generic;

namespace Infrastructure.Models;

public partial class Productvariant
{
    public string Id { get; set; } = null!;

    public string ProductId { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Sku { get; set; }

    public decimal? PriceAdjustment { get; set; }

    public string? AttributeName { get; set; }

    public string? AttributeValue { get; set; }

    public string? ImageUrl { get; set; }

    public bool? IsActive { get; set; }

    public int? DisplayOrder { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }

    public virtual ICollection<Cartitem> Cartitems { get; set; } = new List<Cartitem>();

    public virtual ICollection<Inventory> Inventories { get; set; } = new List<Inventory>();

    public virtual ICollection<Orderitem> Orderitems { get; set; } = new List<Orderitem>();

    public virtual Product Product { get; set; } = null!;
}
