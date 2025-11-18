using Domain.Entities.Cart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Repositories
{
    public interface ICartRepository
    {
        Task<Cart?> GetCartByUserIdAsync(string userId);
        Task<Cart?> GetByIdAsync(string cartId);
        Task<IEnumerable<Cart>> GetAllCartsAsync();

        Task<Cart> CreateAsync(Cart cart);
        Task<Cart> UpdateAsync(Cart cart);
        Task<bool> DeleteAsync(string cartId);

        Task<CartItem?> AddOrUpdateCartItemAsync(string userId, CartItem newItem);

        Task<bool> RemoveCartItemAsync(string userId, string itemId);
        Task<bool> ClearCartAsync(string userId);
    }
}
