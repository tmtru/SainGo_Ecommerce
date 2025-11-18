using Application.Common.Pagination;
using Application.Dtos;
using Domain.Entities.Inventory;
using Domain.Entities.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetAllAsync();
        Task<IEnumerable<Product>> GetAllForAdminAsync();
		Task<Product> GetByIdAsync(string id);
        Task<IEnumerable<Product>> GetByStoreIdAsync(string storeId);
        Task<IEnumerable<Product>> SearchAsync(string keyword);
        Task<IEnumerable<Product>> GetFeaturedAsync(int count);
		Task<Product> CreateProductAsync(CreateProductDto dto);
		Task<Product?> UpdateAsync(UpdateProductDto product);
        Task<bool> DeleteAsync(string id);
        Task<PagingResult<Product>> GetFilteredProductsAsync(ProductFilterDto filter);
        Task<Inventory> AddInventoryToExistingProductAsync(AddInventoryDto dto);

        Task<bool> UpdateStatusAsync(string productId, bool status);
		Task<bool> UpdateIsFeaturedAsync(string productId, bool isFeatured);

		Task<PagingResult<Product>> GetFilteredProductsForAdminAsync(ProductFilterDto filter);
        Task<IEnumerable<Product>> GetBestSaleProductsAsync(int count);

	}
}
