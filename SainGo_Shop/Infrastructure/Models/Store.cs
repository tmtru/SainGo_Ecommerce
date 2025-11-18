using System;
using System.Collections.Generic;

namespace Infrastructure.Models;

public partial class Store
{
    public string Id { get; set; } = null!;

    public string OwnerId { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string Slug { get; set; } = null!;

    public string? Description { get; set; }

    public string? LogoUrl { get; set; }

    public string? CoverImageUrl { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public string? CategoryId { get; set; }

    public string FullAddress { get; set; } = null!;

    public string? Ward { get; set; }

    public string? District { get; set; }

    public string? City { get; set; }

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public TimeOnly? OpeningTime { get; set; }

    public TimeOnly? ClosingTime { get; set; }

    public decimal? MinOrderAmount { get; set; }

    public decimal? DeliveryFee { get; set; }

    public int? DeliveryRadius { get; set; }

    public decimal? AverageRating { get; set; }

    public int? TotalReviews { get; set; }

    public bool? IsActive { get; set; }

    public bool? IsVerified { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }

    public virtual ICollection<Cart> Carts { get; set; } = new List<Cart>();

    public virtual Storecategory? Category { get; set; }

    public virtual ICollection<Inventory> Inventories { get; set; } = new List<Inventory>();

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual User Owner { get; set; } = null!;

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();

    public virtual ICollection<Storehour> Storehours { get; set; } = new List<Storehour>();

    public virtual ICollection<Storereview> Storereviews { get; set; } = new List<Storereview>();
}
