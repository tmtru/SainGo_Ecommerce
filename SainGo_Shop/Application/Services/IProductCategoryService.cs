using Application.Dtos;
using Domain.Entities.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
	public interface IProductCategoryService
	{
		Task<IEnumerable<ProductMainCategory>> GetAllMainCategoriesAsync();
		Task<ProductMainCategory?> GetMainCategoryByIdAsync(string id);
		Task<ProductMainCategory> CreateMainCategoryAsync(CreateOrUpdateCategoryDto category);
		Task<ProductMainCategory?> UpdateMainCategoryAsync(CreateOrUpdateCategoryDto category);
		Task<bool> DeleteMainCategoryAsync(string id);

		Task<IEnumerable<ProductSubCategory>> GetSubCategoriesByMainIdAsync(string mainCategoryId);
		Task<ProductSubCategory?> GetSubCategoryByIdAsync(string id);
		Task<ProductSubCategory> CreateSubCategoryAsync(SubCategoryDto subCategory);
		Task<ProductSubCategory?> UpdateSubCategoryAsync(SubCategoryDto subCategory);
		Task<bool> DeleteSubCategoryAsync(string id);

		//admin
		Task<IEnumerable<ProductMainCategory>> GetAllMainCategoriesForAdminAsync();
	}
}
