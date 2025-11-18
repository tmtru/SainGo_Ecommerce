using Application.Common.CustomException;
using Application.Dtos;
using Application.Repositories;
using Domain.Entities.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
	public class ProductCategoryService : IProductCategoryService
	{
		private readonly IProductCategoryRepository _repository;

		public ProductCategoryService(IProductCategoryRepository repository)
		{
			_repository = repository;
		}

		/// <summary>Lấy tất cả danh mục chính</summary>
		public async Task<IEnumerable<ProductMainCategory>> GetAllMainCategoriesAsync()
		{
			var categories = await _repository.GetAllMainCategoriesAsync();
			return categories.Where(c => c.IsActive && c.DeletedAt == null);
		}

		public async Task<IEnumerable<ProductMainCategory>> GetAllMainCategoriesForAdminAsync()
		{
			var categories = await _repository.GetAllMainCategoriesForAdminAsync();
			return categories.Where(c => c.DeletedAt == null);
		}
		/// <summary>Lấy danh mục chính theo ID</summary>
		public async Task<ProductMainCategory?> GetMainCategoryByIdAsync(string id)
		{
			if (string.IsNullOrWhiteSpace(id))
				throw new AppException("ID danh mục chính không được để trống.", 400);

			var category = await _repository.GetMainCategoryByIdAsync(id);
			if (category == null || category.DeletedAt != null)
				throw new AppException("Không tìm thấy danh mục chính.", 404);

			return category;
		}

		/// <summary>Lấy danh sách danh mục phụ theo danh mục chính</summary>
		public async Task<IEnumerable<ProductSubCategory>> GetSubCategoriesByMainIdAsync(string mainCategoryId)
		{
			if (string.IsNullOrWhiteSpace(mainCategoryId))
				throw new AppException("ID danh mục chính không được để trống.", 400);

			var list = await _repository.GetSubCategoriesByMainIdAsync(mainCategoryId);
			return list.Where(c => c.IsActive && c.DeletedAt == null);
		}

		/// <summary>Lấy danh mục phụ theo ID</summary>
		public async Task<ProductSubCategory?> GetSubCategoryByIdAsync(string id)
		{
			if (string.IsNullOrWhiteSpace(id))
				throw new AppException("ID danh mục phụ không được để trống.", 400);

			var sub = await _repository.GetSubCategoryByIdAsync(id);
			if (sub == null || sub.DeletedAt != null)
				throw new AppException("Không tìm thấy danh mục phụ.", 404);

			return sub;
		}

		// Tạo danh mục chính
		public async Task<ProductMainCategory> CreateMainCategoryAsync(CreateOrUpdateCategoryDto dto)
		{
			if (string.IsNullOrWhiteSpace(dto.Name))
				throw new AppException("Tên danh mục chính không được để trống.", 400);

			var mainCategory = new ProductMainCategory
			{
				Id = Guid.NewGuid().ToString(),
				Name = dto.Name,
				Slug = dto.Slug,
				Description = dto.Description,
				ImageUrl = dto.ImageUrl,
				IconUrl = dto.IconUrl,
				DisplayOrder = dto.DisplayOrder,
				IsActive = dto.IsActive ?? true,
				CreatedAt = DateTime.UtcNow,
				Productsubcategories = dto.productSubCategoryIds?.Select(id => new ProductSubCategory
				{
					Id = id
				}).ToList() ?? new List<ProductSubCategory>()
			};

			return await _repository.CreateMainCategoryAsync(mainCategory);
		}


		// Cập nhật danh mục chính
		public async Task<ProductMainCategory?> UpdateMainCategoryAsync(CreateOrUpdateCategoryDto dto)
		{
			if (string.IsNullOrWhiteSpace(dto.Id))
				throw new AppException("ID danh mục chính không được để trống.", 400);

			var mainCategory = new ProductMainCategory
			{
				Id = dto.Id,
				Name = dto.Name,
				Slug = dto.Slug,
				Description = dto.Description,
				ImageUrl = dto.ImageUrl,
				IconUrl = dto.IconUrl,
				DisplayOrder = dto.DisplayOrder,
				IsActive = dto.IsActive ?? true,
				//Productsubcategories = dto.productSubCategoryIds?.Select(id => new ProductSubCategory
				//{
				//	Id = id
				//}).ToList() ?? new List<ProductSubCategory>()
			};

			var updated = await _repository.UpdateMainCategoryAsync(mainCategory);
			if (updated == null)
				throw new AppException("Không tìm thấy danh mục chính để cập nhật.", 404);

			return updated;
		}


		// Xoá mềm danh mục chính
		public async Task<bool> DeleteMainCategoryAsync(string id)
		{
			if (string.IsNullOrWhiteSpace(id))
				throw new AppException("ID danh mục chính không được để trống.", 400);

			var result = await _repository.DeleteMainCategoryAsync(id);
			if (!result)
				throw new AppException("Không tìm thấy danh mục chính để xoá.", 404);

			return result;
		}

		// Tạo danh mục phụ
		public async Task<ProductSubCategory> CreateSubCategoryAsync(SubCategoryDto dto)
		{
			if (string.IsNullOrWhiteSpace(dto.MainCategoryId))
				throw new AppException("Danh mục phụ phải thuộc một danh mục chính.", 400);

			if (string.IsNullOrWhiteSpace(dto.Name))
				throw new AppException("Tên danh mục phụ không được để trống.", 400);

			var subCategory = new ProductSubCategory
			{
				Id = Guid.NewGuid().ToString(),
				MainCategoryId = dto.MainCategoryId,
				Name = dto.Name,
				Slug = dto.Slug,
				Description = dto.Description,
				ImageUrl = dto.ImageUrl,
				DisplayOrder = dto.DisplayOrder ?? 0,
				IsActive = dto.IsActive ?? true,
				CreatedAt = DateTime.UtcNow
			};

			return await _repository.CreateSubCategoryAsync(subCategory);
		}


		// Cập nhật danh mục phụ
		public async Task<ProductSubCategory?> UpdateSubCategoryAsync(SubCategoryDto dto)
		{
			if (string.IsNullOrWhiteSpace(dto.Id))
				throw new AppException("ID danh mục phụ không được để trống.", 400);

			var subCategory = new ProductSubCategory
			{
				Id = dto.Id,
				MainCategoryId = dto.MainCategoryId!,
				Name = dto.Name,
				Slug = dto.Slug,
				Description = dto.Description,
				ImageUrl = dto.ImageUrl,
				DisplayOrder = dto.DisplayOrder ?? 0,
				IsActive = dto.IsActive ?? true,
			};

			var updated = await _repository.UpdateSubCategoryAsync(subCategory);
			if (updated == null)
				throw new AppException("Không tìm thấy danh mục phụ để cập nhật.", 404);

			return updated;
		}


		// Xoá mềm danh mục phụ
		public async Task<bool> DeleteSubCategoryAsync(string id)
		{
			if (string.IsNullOrWhiteSpace(id))
				throw new AppException("ID danh mục phụ không được để trống.", 400);

			var result = await _repository.DeleteSubCategoryAsync(id);
			if (!result)
				throw new AppException("Không tìm thấy danh mục phụ để xoá.", 404);

			return result;
		}


	}
}
