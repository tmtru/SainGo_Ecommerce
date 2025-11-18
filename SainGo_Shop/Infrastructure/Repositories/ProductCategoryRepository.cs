using Application.Repositories;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Domain.Entities.Product;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class ProductCategoryRepository : IProductCategoryRepository
	{
		private readonly SaingomartContext _context;
		private readonly IMapper _mapper;

		public ProductCategoryRepository(SaingomartContext context, IMapper mapper)
		{
			_context = context;
			_mapper = mapper;
		}

		public async Task<IEnumerable<ProductMainCategory>> GetAllMainCategoriesAsync()
		{
			return await _context.Productmaincategories
				.Where(c => c.DeletedAt == null && c.IsActive == true)
				.Include(c => c.Productsubcategories)
				.ProjectTo<ProductMainCategory>(_mapper.ConfigurationProvider)
				.ToListAsync();
		}
		public async Task<IEnumerable<ProductMainCategory>> GetAllMainCategoriesForAdminAsync()
		{
			return await _context.Productmaincategories
				.Where(c => c.DeletedAt == null)
				.Include(c => c.Productsubcategories)
				.ProjectTo<ProductMainCategory>(_mapper.ConfigurationProvider)
				.ToListAsync();
		}
		public async Task<IEnumerable<ProductSubCategory>> GetSubCategoriesByMainIdAsync(string mainCategoryId)
		{
			return await _context.Productsubcategories
				.Where(sc => sc.DeletedAt == null && sc.IsActive == true && sc.MainCategoryId == mainCategoryId)
				.ProjectTo<ProductSubCategory>(_mapper.ConfigurationProvider)
				.ToListAsync();
		}

		public async Task<ProductMainCategory?> GetMainCategoryByIdAsync(string id)
		{
			var entity = await _context.Productmaincategories
				.Where(c => c.Id == id && c.DeletedAt == null)
				.ProjectTo<ProductMainCategory>(_mapper.ConfigurationProvider)
				.FirstOrDefaultAsync();

			return entity;
		}

		public async Task<ProductSubCategory?> GetSubCategoryByIdAsync(string id)
		{
			var entity = await _context.Productsubcategories
				.Where(sc => sc.Id == id && sc.DeletedAt == null)
				.ProjectTo<ProductSubCategory>(_mapper.ConfigurationProvider)
				.FirstOrDefaultAsync();

			return entity;
		}

		public async Task<ProductMainCategory> CreateMainCategoryAsync(ProductMainCategory mainCategory)
		{
			var entity = new Infrastructure.Models.Productmaincategory
			{
				Id = mainCategory.Id,
				Name = mainCategory.Name,
				Slug = mainCategory.Slug,
				Description = mainCategory.Description,
				ImageUrl = mainCategory.ImageUrl,
				IconUrl = mainCategory.IconUrl,
				DisplayOrder = mainCategory.DisplayOrder,
				IsActive = mainCategory.IsActive,
				CreatedAt = mainCategory.CreatedAt
			};

			// Nếu có danh sách sub category Ids
			if (mainCategory.Productsubcategories != null && mainCategory.Productsubcategories.Any())
			{
				var subIds = mainCategory.Productsubcategories.Select(s => s.Id).ToList();

				var subEntities = await _context.Productsubcategories
					.Where(s => subIds.Contains(s.Id) && s.DeletedAt == null)
					.ToListAsync();

				foreach (var sub in subEntities)
				{
					sub.MainCategoryId = entity.Id; // Gán quan hệ
				}

				entity.Productsubcategories = subEntities;
			}

			_context.Productmaincategories.Add(entity);
			await _context.SaveChangesAsync();

			return _mapper.Map<ProductMainCategory>(entity);
		}


		public async Task<ProductMainCategory?> UpdateMainCategoryAsync(ProductMainCategory mainCategory)
		{
			var entity = await _context.Productmaincategories
				.Include(c => c.Productsubcategories)
				.FirstOrDefaultAsync(c => c.Id == mainCategory.Id && c.DeletedAt == null);

			if (entity == null) return null;

			entity.Name = mainCategory.Name;
			entity.Slug = mainCategory.Slug;
			entity.Description = mainCategory.Description;
			entity.ImageUrl = mainCategory.ImageUrl;
			entity.IconUrl = mainCategory.IconUrl;
			entity.DisplayOrder = mainCategory.DisplayOrder;
			entity.IsActive = mainCategory.IsActive;

			// Cập nhật lại danh sách sub category (nếu có truyền)
			if (mainCategory.Productsubcategories != null && mainCategory.Productsubcategories.Count() >0)
			{
				// Xóa liên kết cũ
				var oldSubs = await _context.Productsubcategories
					.Where(s => s.MainCategoryId == entity.Id && s.DeletedAt == null)
					.ToListAsync();

				foreach (var sub in oldSubs)
				{
					sub.MainCategoryId = null;
				}

				// Gán lại các sub mới
				var subIds = mainCategory.Productsubcategories.Select(s => s.Id).ToList();

				var newSubs = await _context.Productsubcategories
					.Where(s => subIds.Contains(s.Id) && s.DeletedAt == null)
					.ToListAsync();

				foreach (var sub in newSubs)
				{
					sub.MainCategoryId = entity.Id;
				}
			}

			await _context.SaveChangesAsync();
			return _mapper.Map<ProductMainCategory>(entity);
		}


		public async Task<bool> DeleteMainCategoryAsync(string id)
		{
			var entity = await _context.Productmaincategories.FirstOrDefaultAsync(c => c.Id == id && c.DeletedAt == null);
			if (entity == null) return false;

			entity.DeletedAt = DateTime.UtcNow;
			await _context.SaveChangesAsync();
			return true;
		}
		public async Task<ProductSubCategory> CreateSubCategoryAsync(ProductSubCategory subCategory)
		{
			var entity = new Infrastructure.Models.Productsubcategory
			{
				Id = Guid.NewGuid().ToString(),
				MainCategoryId = subCategory.MainCategoryId,
				Name = subCategory.Name,
				Slug = subCategory.Slug,
				Description = subCategory.Description,
				ImageUrl = subCategory.ImageUrl,
				DisplayOrder = subCategory.DisplayOrder,
				IsActive = subCategory.IsActive,
				CreatedAt = DateTime.UtcNow
			};

			_context.Productsubcategories.Add(entity);
			await _context.SaveChangesAsync();

			return _mapper.Map<ProductSubCategory>(entity);
		}

		public async Task<ProductSubCategory?> UpdateSubCategoryAsync(ProductSubCategory subCategory)
		{
			var entity = await _context.Productsubcategories.FirstOrDefaultAsync(s => s.Id == subCategory.Id && s.DeletedAt == null);
			if (entity == null) return null;

			entity.MainCategoryId = subCategory.MainCategoryId;
			entity.Name = subCategory.Name;
			entity.Slug = subCategory.Slug;
			entity.Description = subCategory.Description;
			entity.ImageUrl = subCategory.ImageUrl;
			entity.DisplayOrder = subCategory.DisplayOrder;
			entity.IsActive = subCategory.IsActive;

			await _context.SaveChangesAsync();
			return _mapper.Map<ProductSubCategory>(entity);
		}

		public async Task<bool> DeleteSubCategoryAsync(string id)
		{
			var entity = await _context.Productsubcategories.FirstOrDefaultAsync(s => s.Id == id && s.DeletedAt == null);
			if (entity == null) return false;

			entity.DeletedAt = DateTime.UtcNow;
			await _context.SaveChangesAsync();
			return true;
		}
	}
}
