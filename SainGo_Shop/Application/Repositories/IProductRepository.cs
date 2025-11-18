using Application.Common.Pagination;
using Application.Dtos;
using Domain.Entities.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Repositories
{
    public interface IProductRepository
    {
        Task<Product?> GetByIdAsync(string id);
        Task<IEnumerable<Product>> GetAllAsync();
        Task<IEnumerable<Product>> GetByStoreIdAsync(string storeId);
        Task<IEnumerable<Product>> SearchAsync(string keyword);
        Task<IEnumerable<Product>> GetFeaturedAsync(int count);
        Task<Product> CreateAsync(Product product);
        Task<Product?> UpdateAsync(Product product);
        Task<bool> DeleteAsync(string id);
        Task<PagingResult<Product>> GetFilteredProductsAsync(ProductFilterDto request);
		Task<PagingResult<Product>> GetFilteredProductsForAdminAsync(ProductFilterDto request);
		Task<List<ProductVariant>> GetProductVariantsAsync(string productId);

		Task<ProductVariant?> GetProductVariantByIdAsync(string variantId);
		Task<ProductVariant> CreateVariantAsync(ProductVariant variant);

        Task<bool> UpdateStatus(string productId, bool status);
        Task<bool> UpdateIsFeatured(string productId, bool isFeatured);
        Task<IEnumerable<Product>> GetBestSaleProductsAsync(int count);
	}
}
