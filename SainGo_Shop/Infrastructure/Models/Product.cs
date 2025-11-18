using System;
using System.Collections.Generic;

namespace Infrastructure.Models;

public partial class Product
{
    public string Id { get; set; } = null!;

    public string StoreId { get; set; } = null!;

    public string MainCategoryId { get; set; } = null!;

    public string? SubCategoryId { get; set; }

    public string? BrandId { get; set; }

    public string Name { get; set; } = null!;

    public string Slug { get; set; } = null!;

    public string? Description { get; set; }

    public string? ShortDescription { get; set; }

    public string? Sku { get; set; }

    public string? Barcode { get; set; }

    public decimal BasePrice { get; set; }

    public decimal? SalePrice { get; set; }

    public decimal? CostPrice { get; set; }

    public decimal? Weight { get; set; }

    public string? Dimensions { get; set; }

    public string Unit { get; set; } = null!;

    public string? UnitSize { get; set; }

    public string? ThumbnailUrl { get; set; }

    public string? ImageUrls { get; set; }

    public int? LowStockThreshold { get; set; }

    public int? MaxOrderQuantity { get; set; }

    public int? MinOrderQuantity { get; set; }

    public bool? IsAvailable { get; set; }

    public bool? IsFeatured { get; set; }

    public bool? IsOrganic { get; set; }

    public bool? IsFreshProduct { get; set; }

    public bool? HasExpiryDate { get; set; }

    public DateOnly? ExpiryDate { get; set; }

    public string? MetaTitle { get; set; }

    public string? MetaDescription { get; set; }

    public int? DisplayOrder { get; set; }

    public decimal? AverageRating { get; set; }

    public int? TotalReviews { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }

    public string? CurrentSaleProgramId { get; set; }

    public bool? IsOnSale { get; set; }

    public string? SaleBadgeText { get; set; }

    public virtual Brand? Brand { get; set; }

    public virtual ICollection<Cartitem> Cartitems { get; set; } = new List<Cartitem>();

    public virtual Saleprogram? CurrentSaleProgram { get; set; }

    public virtual ICollection<Inventory> Inventories { get; set; } = new List<Inventory>();

    public virtual Productmaincategory MainCategory { get; set; } = null!;

    public virtual ICollection<Orderitem> Orderitems { get; set; } = new List<Orderitem>();

    public virtual ICollection<Productreview> Productreviews { get; set; } = new List<Productreview>();

    public virtual ICollection<Productvariant> Productvariants { get; set; } = new List<Productvariant>();

    public virtual Store Store { get; set; } = null!;

    public virtual Productsubcategory? SubCategory { get; set; }
}
