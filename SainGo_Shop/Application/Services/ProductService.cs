using Application.Common.CustomException;
using Application.Common.Pagination;
using Application.Common.UnitOfWork;
using Application.Dtos;
using Application.Dtos.Common;
using Application.Repositories;
using Application.Services.ImgService;
using Domain.Entities.Inventory;
using Domain.Entities.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace Application.Services
{
	public class ProductService : IProductService
	{
		private readonly IProductRepository _productRepository;
		private readonly IInventoryRepository _inventoryRepository;
		private readonly IImageService _imageService;
		private readonly IUnitOfWork _unitOfWork;

		public ProductService(
			IProductRepository productRepository,
			IInventoryRepository inventoryRepository,
			IUnitOfWork unitOfWork,
			IImageService imageService)
		{
			_productRepository = productRepository;
			_inventoryRepository = inventoryRepository;
			_unitOfWork = unitOfWork;
			_imageService = imageService;
		}

		public async Task<IEnumerable<Product>> GetAllAsync()
		{
			var products = await _productRepository.GetAllAsync();
			return products.Where(p => p.IsAvailable == true && p.DeletedAt == null);
		}
		public async Task<IEnumerable<Product>> GetAllForAdminAsync()
		{
			var products = await _productRepository.GetAllAsync();
			return products.Where(p => p.DeletedAt == null);
		}

		public async Task<Product> GetByIdAsync(string id)
		{
			if (string.IsNullOrWhiteSpace(id))
				throw new AppException("Mã sản phẩm không được để trống.", 400);

			var product = await _productRepository.GetByIdAsync(id);
			var productvariants = await _productRepository.GetProductVariantsAsync(id);
			if (product == null || product.DeletedAt != null)
				throw new AppException("Không tìm thấy sản phẩm.", 404);
			product.Productvariants = productvariants;
			return product;
		}

		public async Task<IEnumerable<Product>> GetByStoreIdAsync(string storeId)
		{
			if (string.IsNullOrWhiteSpace(storeId))
				throw new AppException("Mã cửa hàng không được để trống.", 400);

			var products = await _productRepository.GetByStoreIdAsync(storeId);
			return products.Where(p => p.IsAvailable == true && p.DeletedAt == null);
		}

		public async Task<IEnumerable<Product>> SearchAsync(string keyword)
		{
			if (string.IsNullOrWhiteSpace(keyword))
				throw new AppException("Từ khóa tìm kiếm không được để trống.", 400);

			var results = await _productRepository.SearchAsync(keyword);
			return results.Where(p => p.IsAvailable == true && p.DeletedAt == null);
		}

		public async Task<IEnumerable<Product>> GetFeaturedAsync(int count)
		{
			if (count <= 0)
				throw new AppException("Số lượng sản phẩm nổi bật phải lớn hơn 0.", 400);

			var products = await _productRepository.GetFeaturedAsync(count);
			return products.Where(p => p.IsAvailable == true && p.DeletedAt == null);
		}

		public async Task<Product?> UpdateAsync(UpdateProductDto dto)
		{
			if (string.IsNullOrWhiteSpace(dto.Id))
				throw new AppException("Mã sản phẩm không được để trống.", 400);

			var existing = await _productRepository.GetByIdAsync(dto.Id);
			if (existing == null || existing.DeletedAt != null)
				throw new AppException("Không tìm thấy sản phẩm.", 404);

			existing.MainCategoryId = dto.MainCategoryId;

			if (string.IsNullOrWhiteSpace(dto.SubCategoryId))
			{
				existing.SubCategoryId = null;
			}

			if (string.IsNullOrWhiteSpace(dto.BrandId))
			{
				existing.BrandId = null;
			}
			var inventoryStock = dto.InitialStock;
			if (inventoryStock != null)
			{
				await _inventoryRepository.UpdateStockAsync(existing.Id, null, inventoryStock.Value);
            }

            existing.Name = dto.Name;
			existing.Slug = dto.Slug;
			existing.Description = dto.Description;
			existing.ShortDescription = dto.ShortDescription;
			existing.Sku = dto.Sku;
			existing.Barcode = dto.Barcode;

			existing.BasePrice = dto.BasePrice;
			existing.SalePrice = dto.SalePrice;
			existing.CostPrice = dto.CostPrice;
			existing.Weight = dto.Weight;
			existing.Dimensions = dto.Dimensions;

			existing.Unit = dto.Unit;
			existing.UnitSize = dto.UnitSize;
			existing.ThumbnailUrl = dto.ThumbnailUrl;

			existing.ImageUrls = JsonSerializer.Serialize(dto.ImageUrls?
				.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
				?? new string[0]);

			existing.LowStockThreshold = dto.LowStockThreshold;
			existing.MaxOrderQuantity = dto.MaxOrderQuantity;
			existing.MinOrderQuantity = dto.MinOrderQuantity;

			existing.IsAvailable = dto.IsAvailable ?? existing.IsAvailable;
			existing.IsFeatured = dto.IsFeatured ?? existing.IsFeatured;
			existing.IsOrganic = dto.IsOrganic ?? existing.IsOrganic;
			existing.IsFreshProduct = dto.IsFreshProduct ?? existing.IsFreshProduct;

			existing.MetaTitle = dto.MetaTitle;
			existing.MetaDescription = dto.MetaDescription;

			existing.DisplayOrder = dto.DisplayOrder;
			existing.UpdatedAt = DateTime.UtcNow;

			await _productRepository.UpdateAsync(existing);
			await _unitOfWork.SaveChangesAsync();

			return existing;
		}




		public async Task<bool> DeleteAsync(string id)
		{
			var product = await _productRepository.GetByIdAsync(id);
			if (product == null || product.DeletedAt != null)
				return false;

			product.DeletedAt = DateTime.UtcNow;
			await _productRepository.UpdateAsync(product);
			await _unitOfWork.SaveChangesAsync(); // ✅ Commit soft-delete

			return true;
		}

		public async Task<PagingResult<Product>> GetFilteredProductsAsync(ProductFilterDto filter)
		{
			if (filter.PageNumber <= 0 || filter.PageSize <= 0)
				throw new AppException("Thông tin phân trang không hợp lệ.", 400);

			return await _productRepository.GetFilteredProductsAsync(filter);
		}

		public async Task<Product> CreateProductAsync(CreateProductDto dto)
		{
			var product = new Product
			{
				Id = Guid.NewGuid().ToString(),
				StoreId = "586381d0-4996-11f0-89a7-088fc305c6a8",
				MainCategoryId = dto.MainCategoryId,
				SubCategoryId = dto.SubCategoryId,
				BrandId = dto.BrandId,

				Name = dto.Name,
				Slug = dto.Slug,
				Description = dto.Description,
				ShortDescription = dto.ShortDescription,
				Sku = dto.Sku,
				Barcode = dto.Barcode,

				BasePrice = dto.BasePrice,
				SalePrice = dto.SalePrice,
				CostPrice = dto.CostPrice,
				Weight = dto.Weight,
				Dimensions = dto.Dimensions,

				Unit = dto.Unit,
				UnitSize = dto.UnitSize,
				ThumbnailUrl = dto.ThumbnailUrl,
				ImageUrls = JsonSerializer.Serialize(dto.ImageUrls?
				.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries) 
				?? new string[0]),


				LowStockThreshold = dto.LowStockThreshold,
				MaxOrderQuantity = dto.MaxOrderQuantity,
				MinOrderQuantity = dto.MinOrderQuantity,

				IsAvailable = dto.IsAvailable,
				IsFeatured = dto.IsFeatured,
				IsOrganic = dto.IsOrganic,
				IsFreshProduct = dto.IsFreshProduct,
				MetaTitle = dto.MetaTitle,
				MetaDescription = dto.MetaDescription,

				DisplayOrder = dto.DisplayOrder,
				CreatedAt = DateTime.UtcNow
			};

			product = await _productRepository.CreateAsync(product);

			if (dto.Variants != null && dto.Variants.Any())
			{
				foreach (var variantDto in dto.Variants)
				{
					var variant = new ProductVariant
					{
						Id = Guid.NewGuid().ToString(),
						ProductId = product.Id!,
						Name = variantDto.Name,
						Sku = variantDto.Sku,
						PriceAdjustment = variantDto.PriceAdjustment,
						AttributeName = variantDto.AttributeName,
						AttributeValue = variantDto.AttributeValue,
						IsActive = true,
						CreatedAt = DateTime.UtcNow
					};

					await _productRepository.CreateVariantAsync(variant);

					if (variantDto.InitialStock.HasValue)
					{
						await _inventoryRepository.CreateAsync(new Inventory
						{
							Id = Guid.NewGuid().ToString(),
							StoreId = "586381d0-4996-11f0-89a7-088fc305c6a8",
							ProductId = product.Id,
							ProductVariantId = variant.Id,
							Quantity = variantDto.InitialStock.Value,
							ReservedQuantity = 0,
							CreatedAt = DateTime.UtcNow
						});
					}
				}
			}
			else if (dto.InitialStock.HasValue)
			{
				await _inventoryRepository.CreateAsync(new Inventory
				{
					Id = Guid.NewGuid().ToString(),
					StoreId = "586381d0-4996-11f0-89a7-088fc305c6a8",
					ProductId = product.Id,
					ProductVariantId = null,
					Quantity = dto.InitialStock.Value,
					ReservedQuantity = 0,
					CreatedAt = DateTime.UtcNow
				});
			}

			await _unitOfWork.SaveChangesAsync();

			return product;
		}

		public async Task<Inventory> AddInventoryToExistingProductAsync(AddInventoryDto dto)
		{
			if (string.IsNullOrWhiteSpace(dto.ProductId))
				throw new AppException("Mã sản phẩm không được để trống.", 400);

			var product = await _productRepository.GetByIdAsync(dto.ProductId);
			if (product == null || product.DeletedAt != null)
				throw new AppException("Sản phẩm không tồn tại hoặc đã bị xoá.", 404);

			if (!string.IsNullOrWhiteSpace(dto.ProductVariantId))
			{
				var variant = await _productRepository.GetProductVariantByIdAsync(dto.ProductVariantId);
				if (variant == null || variant.ProductId != dto.ProductId)
					throw new AppException("Biến thể không hợp lệ hoặc không thuộc sản phẩm này.", 400);
			}

			var inventory = new Inventory
			{
				Id = Guid.NewGuid().ToString(),
				StoreId = "586381d0-4996-11f0-89a7-088fc305c6a8",
				ProductId = dto.ProductId,
				ProductVariantId = dto.ProductVariantId,
				Quantity = dto.Quantity,
				ReservedQuantity = 0,
				CreatedAt = DateTime.UtcNow
			};

			await _inventoryRepository.CreateAsync(inventory);
			await _unitOfWork.SaveChangesAsync();

			return inventory;
		}

		public async Task<bool> UpdateStatusAsync(string productId, bool status)
		{
			var result = await _productRepository.UpdateStatus(productId, status);
			if (result == null)
				throw new AppException("Không tìm thấy sản phẩm để cập nhật trạng thái.", 404);


			return result;
		}

		public async Task<bool> UpdateIsFeaturedAsync(string productId, bool isFeatured)
		{
			var result = await _productRepository.UpdateIsFeatured(productId, isFeatured);
			if (result == null)
				throw new AppException("Không tìm thấy sản phẩm để cập nhật trạng thái nổi bật.", 404);
			return result;
		}

		public async Task<PagingResult<Product>> GetFilteredProductsForAdminAsync(ProductFilterDto filter)
		{
			if (filter.PageNumber <= 0 || filter.PageSize <= 0)
				throw new AppException("Thông tin phân trang không hợp lệ.", 400);

			return await _productRepository.GetFilteredProductsForAdminAsync(filter);
		}
		public async Task<IEnumerable<Product>> GetBestSaleProductsAsync(int count)
		{
			if (count <= 0)
				throw new AppException("Số lượng sản phẩm giảm giá phải lớn hơn 0.", 400);

			var products = await _productRepository.GetBestSaleProductsAsync(count);
			return products.Where(p => p.IsAvailable == true && p.DeletedAt == null);
		}

	}
}
