using Application.Common.CustomException;
using Application.Common.UnitOfWork;
using Application.Dtos;
using Application.Repositories;
using Domain.Entities.Cart;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Services
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepository;
        private readonly IInventoryRepository _inventoryRepository;
        private readonly IProductRepository _productRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CartService(
            ICartRepository cartRepository,
            IInventoryRepository inventoryRepository,
            IProductRepository productRepository,
            IUnitOfWork unitOfWork)
        {
            _cartRepository = cartRepository;
            _inventoryRepository = inventoryRepository;
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Cart> GetCartByUserIdAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                throw new AppException("Mã người dùng không được để trống.", 400);

            return await _cartRepository.GetCartByUserIdAsync(userId);
        }

        public async Task<CartItem> AddOrUpdateCartItemAsync(string userId, AddCartRequestDto item)
        {
            if (string.IsNullOrWhiteSpace(userId))
                throw new AppException("Mã người dùng không hợp lệ.", 400);

            if (string.IsNullOrWhiteSpace(item.ProductId) || item.Quantity <= 0)
                throw new AppException("Thông tin sản phẩm không hợp lệ.", 400);

            var stock = await _inventoryRepository.GetAvailableStockAsync(item.ProductId, item.ProductVariantId);
            if (!stock.HasValue || stock.Value <= 0)
                throw new AppException("Sản phẩm hiện đã hết hàng.", 400);

            if (item.Quantity > stock.Value)
                throw new AppException($"Chỉ còn {stock.Value} sản phẩm trong kho.", 400);

            var product = await _productRepository.GetByIdAsync(item.ProductId);
            if (product == null)
                throw new AppException("Sản phẩm không tồn tại.", 404);

            decimal price = product.SalePrice ?? product.BasePrice;

            if (!string.IsNullOrWhiteSpace(item.ProductVariantId))
            {
                var variant = await _productRepository.GetProductVariantByIdAsync(item.ProductVariantId);
                if (variant == null || variant.ProductId != item.ProductId)
                    throw new AppException("Biến thể sản phẩm không hợp lệ.", 404);

				price += variant.PriceAdjustment;

			}

			var newCartItem = new CartItem
            {
                ProductId = item.ProductId,
                ProductVariantId = item.ProductVariantId,
                Quantity = item.Quantity,
                UnitPrice = price,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _cartRepository.AddOrUpdateCartItemAsync(userId, newCartItem);

            // Chỉ gọi SaveChangesAsync ở UnitOfWork, repository KHÔNG gọi
            await _unitOfWork.SaveChangesAsync();

            return result;
        }

        public async Task<bool> RemoveCartItemAsync(string userId, string itemId)
        {
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(itemId))
                throw new AppException("Thông tin không hợp lệ.", 400);

            var success = await _cartRepository.RemoveCartItemAsync(userId, itemId);
            if (!success)
                throw new AppException("Không tìm thấy sản phẩm trong giỏ hàng.", 404);

            await _unitOfWork.SaveChangesAsync();

            return true;
        }
         
        public async Task<bool> DeleteCartAsync(string cartId)
        {
            if (string.IsNullOrWhiteSpace(cartId))
                throw new AppException("Mã giỏ hàng không hợp lệ.", 400);

            var success = await _cartRepository.DeleteAsync(cartId);
            if (!success)
                throw new AppException("Không tìm thấy giỏ hàng.", 404);

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<Cart>> GetAllCartsAsync()
        {
            return await _cartRepository.GetAllCartsAsync();
        }
    }
}
