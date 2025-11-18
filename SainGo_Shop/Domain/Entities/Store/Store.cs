using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Store
{
    public class Store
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
        public bool IsActive { get; set; }
        public bool IsVerified { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}
