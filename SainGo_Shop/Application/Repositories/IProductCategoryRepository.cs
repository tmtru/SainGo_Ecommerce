using Domain.Entities.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Repositories
{
	public interface IProductCategoryRepository
	{
		Task<IEnumerable<ProductMainCategory>> GetAllMainCategoriesAsync();
		Task<ProductMainCategory?> GetMainCategoryByIdAsync(string id);
		Task<ProductMainCategory> CreateMainCategoryAsync(ProductMainCategory mainCategory);
		Task<ProductMainCategory?> UpdateMainCategoryAsync(ProductMainCategory mainCategory);
		Task<bool> DeleteMainCategoryAsync(string id);

		// Sub Categories
		Task<IEnumerable<ProductSubCategory>> GetSubCategoriesByMainIdAsync(string mainCategoryId);
		Task<ProductSubCategory?> GetSubCategoryByIdAsync(string id);
		Task<ProductSubCategory> CreateSubCategoryAsync(ProductSubCategory subCategory);
		Task<ProductSubCategory?> UpdateSubCategoryAsync(ProductSubCategory subCategory);
		Task<bool> DeleteSubCategoryAsync(string id);

		//Admin
		Task<IEnumerable<ProductMainCategory>> GetAllMainCategoriesForAdminAsync();
	}
}
