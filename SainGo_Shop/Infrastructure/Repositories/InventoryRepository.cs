using Application.Repositories;
using AutoMapper;
using Domain.Entities.Inventory;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
	public class InventoryRepository : IInventoryRepository
	{
		private readonly SaingomartContext _context;
		private readonly IMapper _mapper;

		public InventoryRepository(SaingomartContext context, IMapper mapper)
		{
			_context = context;
			_mapper = mapper;
		}

		public async Task<int?> GetAvailableStockAsync(string productId, string? productVariantId)
		{
			var query = _context.Inventories
				.AsNoTracking()
				.Include(i => i.Product)
				.Include(i => i.ProductVariant)
				.Where(i =>
					i.ProductId == productId &&
					(string.IsNullOrWhiteSpace(productVariantId)
						? i.ProductVariantId == null
						: i.ProductVariantId == productVariantId) &&
					i.Product.DeletedAt == null &&
					(i.ProductVariant == null || i.ProductVariant.DeletedAt == null)
				);

			return await query.SumAsync(i => i.Quantity - i.ReservedQuantity);
		}

		public async Task<Inventory?> GetInventoryItemAsync(string productId, string? productVariantId)
		{
			var entity = await _context.Inventories
				.AsNoTracking()
				.Include(i => i.Product)
				.Include(i => i.ProductVariant)
				.FirstOrDefaultAsync(i =>
					i.ProductId == productId &&
					(string.IsNullOrWhiteSpace(productVariantId)
						? i.ProductVariantId == null
						: i.ProductVariantId == productVariantId) &&
					i.Product.DeletedAt == null &&
					(i.ProductVariant == null || i.ProductVariant.DeletedAt == null)
				);

			return entity == null ? null : _mapper.Map<Inventory>(entity);
		}

		public async Task<Inventory> CreateAsync(Inventory inventory)
		{
			inventory.Id = Guid.NewGuid().ToString();
			inventory.CreatedAt = DateTime.UtcNow;

			var entity = _mapper.Map<Infrastructure.Models.Inventory>(inventory);
			_context.Inventories.Add(entity); // SaveChanges sẽ do UnitOfWork quản lý

			return _mapper.Map<Inventory>(entity);
		}

		public async Task UpdateInventoryAsync(Inventory inventory)
		{
			var entity = await _context.Inventories.FirstOrDefaultAsync(i => i.Id == inventory.Id);

			if (entity == null)
				throw new InvalidOperationException($"Inventory item with ID {inventory.Id} not found for update.");

			_mapper.Map(inventory, entity);
			entity.UpdatedAt = DateTime.UtcNow;
		}

		public async Task UpdateReservedQuantityAsync(string productId, string? productVariantId, int quantityChange)
		{
			var entity = await _context.Inventories
				.Include(i => i.Product)
				.Include(i => i.ProductVariant)
				.FirstOrDefaultAsync(i =>
					i.ProductId == productId &&
					(string.IsNullOrWhiteSpace(productVariantId)
						? i.ProductVariantId == null
						: i.ProductVariantId == productVariantId) &&
					i.Product.DeletedAt == null &&
					(i.ProductVariant == null || i.ProductVariant.DeletedAt == null)
				);

			if (entity == null)
				throw new InvalidOperationException("Không tìm thấy dòng tồn kho để cập nhật ReservedQuantity.");

			entity.ReservedQuantity += quantityChange;
			entity.UpdatedAt = DateTime.UtcNow;
		}

		public async Task<bool> ReserveStockAsync(string productId, string? productVariantId, int quantity)
		{
			var inventories = await _context.Inventories
				.Include(i => i.Product)
				.Include(i => i.ProductVariant)
				.Where(i =>
					i.ProductId == productId &&
					(string.IsNullOrWhiteSpace(productVariantId)
						? i.ProductVariantId == null
						: i.ProductVariantId == productVariantId) &&
					i.Product.DeletedAt == null &&
					(i.ProductVariant == null || i.ProductVariant.DeletedAt == null)
				)
				.OrderBy(i => i.CreatedAt)
				.ToListAsync();

			if (!inventories.Any()) return false;

			int remaining = quantity;

			foreach (var inv in inventories)
			{
				int available = inv.Quantity - (inv.ReservedQuantity ?? 0);
				if (available <= 0) continue;

				int toReserve = Math.Min(available, remaining);
				inv.ReservedQuantity += toReserve;
				inv.UpdatedAt = DateTime.UtcNow;
				remaining -= toReserve;

				if (remaining <= 0) break;
			}

			return remaining == 0;
		}

		public async Task RestoreStockAsync(string productId, string? productVariantId, int quantity)
		{
			var inventories = await _context.Inventories
				.Include(i => i.Product)
				.Include(i => i.ProductVariant)
				.Where(i =>
					i.ProductId == productId &&
					(string.IsNullOrWhiteSpace(productVariantId)
						? i.ProductVariantId == null
						: i.ProductVariantId == productVariantId) &&
					i.Product.DeletedAt == null &&
					(i.ProductVariant == null || i.ProductVariant.DeletedAt == null)
				)
				.OrderBy(i => i.CreatedAt)
				.ToListAsync();

			if (!inventories.Any())
				throw new InvalidOperationException("Không tìm thấy tồn kho để phục hồi.");

			int remaining = quantity;

			foreach (var inv in inventories)
			{
				int reserved = inv.ReservedQuantity ?? 0;
				if (reserved <= 0) continue;

				int toRestore = Math.Min(reserved, remaining);
				inv.ReservedQuantity -= toRestore;
				inv.UpdatedAt = DateTime.UtcNow;
				remaining -= toRestore;

				if (remaining <= 0) break;
			}
		}

		public async Task<bool> ConfirmStockAsync(string productId, string? productVariantId, int quantity)
		{
			var inventories = await _context.Inventories
				.Where(i =>
					i.ProductId == productId &&
					(string.IsNullOrWhiteSpace(productVariantId)
						? i.ProductVariantId == null
						: i.ProductVariantId == productVariantId))
				.OrderBy(i => i.CreatedAt)
				.ToListAsync();

			if (!inventories.Any()) return false;

			int remaining = quantity;

			foreach (var inv in inventories)
			{
				int reserved = inv.ReservedQuantity ?? 0;
				if (reserved <= 0) continue;

				int toUse = Math.Min(reserved, remaining);
				inv.ReservedQuantity -= toUse;
				inv.Quantity -= toUse;
				inv.UpdatedAt = DateTime.UtcNow;
				remaining -= toUse;

				if (remaining <= 0) break;
			}

			return remaining == 0;
		}

        public async Task<bool> UpdateStockAsync(string productId, string? productVariantId, int quantityChange)
        {
            var entity = await _context.Inventories
                .Include(i => i.Product)
                .Include(i => i.ProductVariant)
                .FirstOrDefaultAsync(i =>
                    i.ProductId == productId &&
                    (string.IsNullOrWhiteSpace(productVariantId)
                        ? i.ProductVariantId == null
                        : i.ProductVariantId == productVariantId) &&
                    i.Product.DeletedAt == null &&
                    (i.ProductVariant == null || i.ProductVariant.DeletedAt == null)
                );
            if (entity == null)
            {
                throw new InvalidOperationException($"Không tìm thấy tồn kho cho sản phẩm {productId} và biến thể {productVariantId}.");
            }
            entity.Quantity = quantityChange;
            entity.UpdatedAt = DateTime.UtcNow;
            return await _context.SaveChangesAsync() > 0;

        }
    }
}
