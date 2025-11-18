using Domain.Entities.Inventory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Repositories
{
	public interface IInventoryRepository
	{
		Task<int?> GetAvailableStockAsync(string productId, string? productVariantId);

		Task<Inventory?> GetInventoryItemAsync(string productId, string? productVariantId);

		Task UpdateInventoryAsync(Inventory inventory);
        Task<bool> UpdateStockAsync(string productId, string? productVariantId, int quantityChange);
        Task UpdateReservedQuantityAsync(string productId, string? productVariantId, int quantityChange);

		Task<bool> ReserveStockAsync(string productId, string? productVariantId, int quantity);
		Task RestoreStockAsync(string productId, string? productVariantId, int quantity);
		Task<bool> ConfirmStockAsync(string productId, string? productVariantId, int quantity);
		Task<Inventory> CreateAsync(Inventory inventory);

	}
}
