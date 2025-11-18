using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CartItem = Domain.Entities.Cart.CartItem;
using Cart = Domain.Entities.Cart.Cart;
using Application.Repositories;
using Infrastructure.Data;

namespace Infrastructure.Repositories
{
	public class CartRepository : ICartRepository
	{
		private readonly SaingomartContext _context;
		private readonly IMapper _mapper;

		public CartRepository(SaingomartContext context, IMapper mapper)
		{
			_context = context;
			_mapper = mapper;
		}

		public async Task<Cart?> GetCartByUserIdAsync(string userId)
		{
			var entity = await _context.Carts
				.Include(c => c.Cartitems.Where(ci => ci.DeletedAt == null))
				.ThenInclude(ci => ci.Product)
				.FirstOrDefaultAsync(c => c.UserId == userId && c.DeletedAt == null);

			return entity == null ? null : _mapper.Map<Cart>(entity);
		}

		public async Task<Cart?> GetByIdAsync(string cartId)
		{
			var entity = await _context.Carts
				.Include(c => c.Cartitems.Where(ci => ci.DeletedAt == null))
				.ThenInclude(ci => ci.Product)
				.FirstOrDefaultAsync(c => c.Id == cartId && c.DeletedAt == null);

			return entity == null ? null : _mapper.Map<Cart>(entity);
		}

		public async Task<IEnumerable<Cart>> GetAllCartsAsync()
		{
			var entities = await _context.Carts
				.Include(c => c.Cartitems.Where(ci => ci.DeletedAt == null))
				.ThenInclude(ci => ci.Product)
				.Where(c => c.DeletedAt == null)
				.ToListAsync();

			return _mapper.Map<IEnumerable<Cart>>(entities);
		}

		public async Task<Cart> CreateAsync(Cart cart)
		{
			var entity = _mapper.Map<Infrastructure.Models.Cart>(cart);
			entity.Id = Guid.NewGuid().ToString();
			entity.CreatedAt = DateTime.UtcNow;

			_context.Carts.Add(entity);
			return _mapper.Map<Cart>(entity);
		}

		public async Task<Cart> UpdateAsync(Cart cart)
		{
			var entity = await _context.Carts
				.Include(c => c.Cartitems)
				.FirstOrDefaultAsync(c => c.Id == cart.Id && c.DeletedAt == null);

			if (entity == null)
				throw new Exception("Không tìm thấy giỏ hàng");

			_mapper.Map(cart, entity);
			entity.UpdatedAt = DateTime.UtcNow;

			return _mapper.Map<Cart>(entity);
		}

		public async Task<bool> DeleteAsync(string cartId)
		{
			var entity = await _context.Carts.FirstOrDefaultAsync(c => c.Id == cartId && c.DeletedAt == null);
			if (entity == null) return false;

			entity.DeletedAt = DateTime.UtcNow;
			return true;
		}

		public async Task<CartItem> AddOrUpdateCartItemAsync(string userId, CartItem newItem)
		{
			var cart = await _context.Carts
				.Include(c => c.Cartitems)
				.FirstOrDefaultAsync(c => c.UserId == userId && c.DeletedAt == null);

			Infrastructure.Models.Cartitem addedOrUpdated;

			if (cart == null)
			{
				var cartItem = _mapper.Map<Infrastructure.Models.Cartitem>(newItem);
				cartItem.Id = Guid.NewGuid().ToString();
				cartItem.CreatedAt = DateTime.UtcNow;

				var newCart = new Infrastructure.Models.Cart
				{
					Id = Guid.NewGuid().ToString(),
					UserId = userId,
					CreatedAt = DateTime.UtcNow,
					UpdatedAt = DateTime.UtcNow,
					Cartitems = new List<Infrastructure.Models.Cartitem> { cartItem }
				};

				_context.Carts.Add(newCart);
				addedOrUpdated = cartItem;
			}
			else
			{
				var existing = cart.Cartitems.FirstOrDefault(i =>
					i.ProductId == newItem.ProductId &&
					i.ProductVariantId == newItem.ProductVariantId &&
					i.DeletedAt == null
				);

				if (existing != null)
				{
					existing.Quantity += newItem.Quantity;
					existing.UpdatedAt = DateTime.UtcNow;
					addedOrUpdated = existing;
				}
				else
				{
					var entityItem = _mapper.Map<Infrastructure.Models.Cartitem>(newItem);
					entityItem.Id = Guid.NewGuid().ToString();
					entityItem.CartId = cart.Id;
					entityItem.CreatedAt = DateTime.UtcNow;
					cart.Cartitems.Add(entityItem);
					addedOrUpdated = entityItem;
				}

				cart.UpdatedAt = DateTime.UtcNow;
			}

			// 👉 Lấy thêm thông tin Product để trả về đầy đủ
			var product = await _context.Products
				.AsNoTracking()
				.FirstOrDefaultAsync(p => p.Id == addedOrUpdated.ProductId);

			var result = _mapper.Map<CartItem>(addedOrUpdated);

			if (product != null)
			{
				result.ProductName = product.Name;
				result.ProductImage = product.ThumbnailUrl;
				result.UnitPrice = product.SalePrice ?? product.BasePrice;
			}

			return result;
		}

		public async Task<bool> RemoveCartItemAsync(string userId, string itemId)
		{
			var cart = await _context.Carts
				.Include(c => c.Cartitems)
				.FirstOrDefaultAsync(c => c.UserId == userId && c.DeletedAt == null);

			if (cart == null) return false;

			var item = cart.Cartitems.FirstOrDefault(i => i.Id == itemId && i.DeletedAt == null);
			if (item == null) return false;

			item.DeletedAt = DateTime.UtcNow;
			cart.UpdatedAt = DateTime.UtcNow;

			return true;
		}
		public async Task<bool> ClearCartAsync(string userId)
        {
            var cart = await _context.Carts
                .Include(c => c.Cartitems)
                .FirstOrDefaultAsync(c => c.UserId == userId && c.DeletedAt == null);

            if (cart == null) return false;

            foreach (var item in cart.Cartitems)
            {
                item.DeletedAt = DateTime.UtcNow;
            }

            cart.UpdatedAt = DateTime.UtcNow;

            return true;
        }
    }
}
