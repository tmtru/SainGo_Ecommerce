using Application.Dtos;
using Domain.Entities.Cart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public interface ICartService
    {
        Task<Cart> GetCartByUserIdAsync(string userId);
        Task<CartItem> AddOrUpdateCartItemAsync(string userId, AddCartRequestDto item);
        Task<bool> RemoveCartItemAsync(string userId, string itemId);
        Task<bool> DeleteCartAsync(string cartId);
        Task<IEnumerable<Cart>> GetAllCartsAsync();
    }
}
