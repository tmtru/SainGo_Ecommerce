using Application.Common.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos
{
    public class ProductFilterDto : PagingRequest
    {
        public string? Keyword { get; set; }
        public string? CategoryId { get; set; }
        public string? StoreId { get; set; }
        public string? BrandId { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public string? SortBy { get; set; } // name, price, createdAt, etc
        public bool SortDesc { get; set; } = false;
    }
}
