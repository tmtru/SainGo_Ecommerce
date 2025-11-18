using Application.Common.Pagination;
using Application.Dtos;
using Application.Repositories;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Domain.Entities.Product;
using Infrastructure.Data;
using Infrastructure.Services.Pagination;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Product = Domain.Entities.Product.Product;

namespace Infrastructure.Repositories
{
	public class ProductRepository : IProductRepository
	{
		private readonly SaingomartContext _context;
		private readonly IMapper _mapper;

		public ProductRepository(SaingomartContext context, IMapper mapper)
		{
			_context = context;
			_mapper = mapper;
		}

		public async Task<Product?> GetByIdAsync(string id)
		{
			var entity = await _context.Products
				.AsNoTracking()
				.Include(p => p.Inventories)
				.Include(p => p.Brand)
				.FirstOrDefaultAsync(p => p.Id == id && p.DeletedAt == null);

			if (entity == null) return null;

			var model = _mapper.Map<Product>(entity);
			model.StockQuantity = entity.Inventories
				.Where(i => i.ProductVariantId == null)
				.Sum(i => i.Quantity - i.ReservedQuantity);
			model.InitialStock = entity.Inventories
                .Where(i => i.ProductVariantId == null)
                .Sum(i => i.Quantity);

            return model;
		}

		public async Task<IEnumerable<Product>> GetAllAsync()
		{
			var entities = await _context.Products
				.AsNoTracking()
				.Include(p => p.Inventories)
				.Where(p => p.DeletedAt == null)
				.ToListAsync();

			return entities.Select(e =>
			{
				var model = _mapper.Map<Product>(e);
				model.StockQuantity = e.Inventories
					.Where(i => i.ProductVariantId == null)
					.Sum(i => i.Quantity - i.ReservedQuantity);
				return model;
			}).ToList();
		}

		public async Task<IEnumerable<Product>> GetByStoreIdAsync(string storeId)
		{
			var entities = await _context.Products
				.AsNoTracking()
				.Include(p => p.Inventories)
				.Where(p => p.StoreId == storeId && p.DeletedAt == null)
				.ToListAsync();

			return entities.Select(e =>
			{
				var model = _mapper.Map<Product>(e);
				model.StockQuantity = e.Inventories
					.Where(i => i.ProductVariantId == null)
					.Sum(i => i.Quantity - i.ReservedQuantity);
				return model;
			}).ToList();
		}


		public async Task<IEnumerable<Product>> SearchAsync(string keyword)
		{
			var entities = await _context.Products
				.AsNoTracking()
				.Include(p => p.Inventories)
				.Where(p => p.Name.Contains(keyword) && p.DeletedAt == null)
				.ToListAsync();

			return entities.Select(e =>
			{
				var model = _mapper.Map<Product>(e);
				model.StockQuantity = e.Inventories
					.Where(i => i.ProductVariantId == null)
					.Sum(i => i.Quantity - i.ReservedQuantity);
				return model;
			}).ToList();
		}


		public async Task<IEnumerable<Product>> GetFeaturedAsync(int count)
		{
			var entities = await _context.Products
				.AsNoTracking()
				.Include(p => p.Inventories)
				.Where(p => p.IsFeatured == true && p.DeletedAt == null)
				.OrderByDescending(p => p.UpdatedAt)
				.Take(count)
				.ToListAsync();

			return entities.Select(e =>
			{
				var model = _mapper.Map<Product>(e);
				model.StockQuantity = e.Inventories
					.Where(i => i.ProductVariantId == null)
					.Sum(i => i.Quantity - i.ReservedQuantity);
				return model;
			}).ToList();
		}


		public async Task<Product> CreateAsync(Product product)
		{
			var entity = _mapper.Map<Infrastructure.Models.Product>(product);
			entity.Id = Guid.NewGuid().ToString();
			entity.CreatedAt = DateTime.UtcNow;

			_context.Products.Add(entity);
			return _mapper.Map<Product>(entity);
		}

		public async Task<Product?> UpdateAsync(Product product)
		{
			var entity = await _context.Products.FirstOrDefaultAsync(p => p.Id == product.Id);
			if (entity == null) return null;

			_mapper.Map(product, entity);
			entity.UpdatedAt = DateTime.UtcNow;

			return _mapper.Map<Product>(entity);
		}

		public async Task<bool> DeleteAsync(string id)
		{
			var entity = await _context.Products.FirstOrDefaultAsync(p => p.Id == id && p.DeletedAt == null);
			if (entity == null) return false;

			entity.DeletedAt = DateTime.UtcNow;

			return true;
		}



		public async Task<PagingResult<Product>> GetFilteredProductsAsync(ProductFilterDto request)
		{
			var query = _context.Products
				.AsNoTracking()
				.Include(p => p.Inventories)
				.Where(p => p.DeletedAt == null && p.IsAvailable == true);

			if (!string.IsNullOrWhiteSpace(request.Keyword))
				query = query.Where(p => p.Name.Contains(request.Keyword));

			if (!string.IsNullOrWhiteSpace(request.CategoryId))
				query = query.Where(p => p.MainCategoryId == request.CategoryId);

			if (!string.IsNullOrWhiteSpace(request.StoreId))
				query = query.Where(p => p.StoreId == request.StoreId);

			if (!string.IsNullOrWhiteSpace(request.BrandId))
				query = query.Where(p => p.BrandId == request.BrandId);

			if (request.MinPrice.HasValue)
			{
				decimal min = request.MinPrice.Value;
				query = query.Where(p =>
					(p.SalePrice != null && p.SalePrice >= min) ||
					(p.SalePrice == null && p.BasePrice >= min));
			}

			if (request.MaxPrice.HasValue)
			{
				decimal max = request.MaxPrice.Value;
				query = query.Where(p =>
					(p.SalePrice != null && p.SalePrice <= max) ||
					(p.SalePrice == null && p.BasePrice <= max));
			}

			if (!string.IsNullOrWhiteSpace(request.SortBy))
			{
				bool desc = request.SortDesc;
				query = request.SortBy.ToLower() switch
				{
					"price" => desc
						? query.OrderByDescending(p => (p.SalePrice.HasValue && p.SalePrice > 0) ? p.SalePrice : p.BasePrice)
	: query.OrderBy(p => (p.SalePrice.HasValue && p.SalePrice > 0) ? p.SalePrice : p.BasePrice),
					"createdat" => desc
						? query.OrderByDescending(p => p.CreatedAt)
						: query.OrderBy(p => p.CreatedAt),
					"name" => desc
						? query.OrderByDescending(p => p.Name)
						: query.OrderBy(p => p.Name),
					_ => query.OrderByDescending(p => p.UpdatedAt)
				};
			}
			else
			{
				query = query.OrderByDescending(p => p.UpdatedAt);
			}

			var pagedEntities = await query
				.Include(p => p.Inventories)
				.ToPagingResultAsync(request.PageNumber, request.PageSize);

			var mappedItems = pagedEntities.Items.Select(entity =>
			{
				var domainModel = _mapper.Map<Product>(entity);


				domainModel.StockQuantity = entity.Inventories
					.Where(i => i.ProductVariantId == null)
					.Sum(i => i.Quantity - i.ReservedQuantity);

				return domainModel;
			}).ToList();

			var result = new PagingResult<Product>(
				mappedItems,
				pagedEntities.TotalItems,
				pagedEntities.CurrentPage,
				pagedEntities.PageSize
			);
			return result;

		}

		public async Task<List<ProductVariant>> GetProductVariantsAsync(string productId)
		{
			var variants = await _context.Productvariants
				.AsNoTracking()
				.Include(v => v.Inventories)
				.Where(v => v.ProductId == productId && v.DeletedAt == null)
				.OrderBy(v => v.DisplayOrder)
				.ToListAsync();

			return variants.Select(v =>
			{
				var model = _mapper.Map<ProductVariant>(v);
				model.StockQuantity = v.Inventories.Sum(i => i.Quantity - i.ReservedQuantity);
				return model;
			}).ToList();
		}


		public async Task<ProductVariant?> GetProductVariantByIdAsync(string variantId)
		{
			var entity = await _context.Productvariants
				.AsNoTracking()
				.Include(v => v.Inventories)
				.FirstOrDefaultAsync(v => v.Id == variantId && v.DeletedAt == null);

			if (entity == null) return null;

			var model = _mapper.Map<ProductVariant>(entity);
			model.StockQuantity = entity.Inventories.Sum(i => i.Quantity - i.ReservedQuantity);
			return model;
		}
		public async Task<ProductVariant> CreateVariantAsync(ProductVariant variant)
		{
			variant.Id = Guid.NewGuid().ToString();
			variant.CreatedAt = DateTime.UtcNow;

			var entity = _mapper.Map<Infrastructure.Models.Productvariant>(variant);
			_context.Productvariants.Add(entity);

			return _mapper.Map<ProductVariant>(entity);
		}
		public async Task<bool> UpdateStatus(string productId, bool status)
		{
			var entity = await _context.Products.FirstOrDefaultAsync(p => p.Id == productId && p.DeletedAt == null);
			if (entity == null) return false;
			entity.IsAvailable = status;
			entity.UpdatedAt = DateTime.UtcNow;
			_context.Products.Update(entity);
			await _context.SaveChangesAsync();
			return true;


		}
		public async Task<bool> UpdateIsFeatured(string productId, bool isFeatured)
		{
			var entity = await _context.Products.FirstOrDefaultAsync(p => p.Id == productId && p.DeletedAt == null);
			if (entity == null) return false;
			entity.IsFeatured = isFeatured;
			entity.UpdatedAt = DateTime.UtcNow;
			_context.Products.Update(entity);
			await _context.SaveChangesAsync();
			return true;
		}

		public async Task<PagingResult<Product>> GetFilteredProductsForAdminAsync(ProductFilterDto request)
		{
			var query = _context.Products
				.AsNoTracking()
				.Include(p => p.Inventories)
				.Where(p => p.DeletedAt == null );

			if (!string.IsNullOrWhiteSpace(request.Keyword))
				query = query.Where(p => p.Name.Contains(request.Keyword));

			if (!string.IsNullOrWhiteSpace(request.CategoryId))
				query = query.Where(p => p.MainCategoryId == request.CategoryId);

			if (!string.IsNullOrWhiteSpace(request.StoreId))
				query = query.Where(p => p.StoreId == request.StoreId);

			if (!string.IsNullOrWhiteSpace(request.BrandId))
				query = query.Where(p => p.BrandId == request.BrandId);

			if (request.MinPrice.HasValue)
			{
				decimal min = request.MinPrice.Value;
				query = query.Where(p =>
					(p.SalePrice != null && p.SalePrice >= min) ||
					(p.SalePrice == null && p.BasePrice >= min));
			}

			if (request.MaxPrice.HasValue)
			{
				decimal max = request.MaxPrice.Value;
				query = query.Where(p =>
					(p.SalePrice != null && p.SalePrice <= max) ||
					(p.SalePrice == null && p.BasePrice <= max));
			}

			if (!string.IsNullOrWhiteSpace(request.SortBy))
			{
				bool desc = request.SortDesc;
				query = request.SortBy.ToLower() switch
				{
					"price" => desc
						? query.OrderByDescending(p => p.SalePrice ?? p.BasePrice)
						: query.OrderBy(p => p.SalePrice ?? p.BasePrice),
					"createdat" => desc
						? query.OrderByDescending(p => p.CreatedAt)
						: query.OrderBy(p => p.CreatedAt),
					"name" => desc
						? query.OrderByDescending(p => p.Name)
						: query.OrderBy(p => p.Name),
					_ => query.OrderByDescending(p => p.UpdatedAt)
				};
			}
			else
			{
				query = query.OrderByDescending(p => p.UpdatedAt);
			}

			var pagedEntities = await query
				.Include(p => p.Inventories)
				.ToPagingResultAsync(request.PageNumber, request.PageSize);

			var mappedItems = pagedEntities.Items.Select(entity =>
			{
				var domainModel = _mapper.Map<Product>(entity);


				domainModel.StockQuantity = entity.Inventories
					.Where(i => i.ProductVariantId == null)
					.Sum(i => i.Quantity - i.ReservedQuantity);

				return domainModel;
			}).ToList();

			var result = new PagingResult<Product>(
				mappedItems,
				pagedEntities.TotalItems,
				pagedEntities.CurrentPage,
				pagedEntities.PageSize
			);
			return result;
		}
		public async Task<IEnumerable<Product>> GetBestSaleProductsAsync(int count)
		{
			var products = await _context.Products
				.AsNoTracking()
				.Include(p => p.Inventories)
				.Where(p => p.DeletedAt == null
						 && p.SalePrice != null
						 && p.SalePrice < p.BasePrice
						 && p.SalePrice > 0) 
				.OrderByDescending(p => ((p.BasePrice - p.SalePrice!.Value) / p.BasePrice))
				.Take(count)
				.ToListAsync();

			var result = products.Select(p =>
			{
				var model = _mapper.Map<Product>(p);
				model.StockQuantity = p.Inventories
					.Where(i => i.ProductVariantId == null)
					.Sum(i => i.Quantity - i.ReservedQuantity);
				return model;
			}).ToList();

			return result;
		}


	}
}
