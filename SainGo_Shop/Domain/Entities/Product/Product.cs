using Domain.Entities.Information;
using Domain.Entities.Product.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Product
{
    public class Product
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

        public ProductUnit Unit { get; set; }
        public string? UnitSize { get; set; }
        public string? ThumbnailUrl { get; set; }
        public string? ImageUrls { get; set; }

        public int? StockQuantity { get; set; }
        public int? InitialStock { get; set; }
        public int? LowStockThreshold { get; set; }
        public int? MaxOrderQuantity { get; set; }
        public int? MinOrderQuantity { get; set; }

        public bool? IsAvailable { get; set; }
        public bool? IsFeatured { get; set; }
        public bool? IsOrganic { get; set; }
        public bool? IsFreshProduct { get; set; }
        public string? MetaTitle { get; set; }
        public string? MetaDescription { get; set; }

        public int? DisplayOrder { get; set; }
        public decimal? AverageRating { get; set; }
        public int? TotalReviews { get; set; }

        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
        
		public Store.Store Store { get; set; } = null!;
        public Brand Brand { get; set; } = null!;

        public List<ProductVariant> Productvariants { get; set; }

	}
}
