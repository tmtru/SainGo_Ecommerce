using Application.Dtos;
using Application.Dtos.Common;
using Application.Services;
using Domain.Entities.Cart;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace SainGoMart.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        private string? GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier);

        /// <summary>Lấy giỏ hàng của người dùng hiện tại</summary>
        [HttpGet("me")]
        public async Task<IActionResult> GetMyCart()
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Ok(new ApiResponse<object>(false, "Không xác định được người dùng", null, 401));

            var cart = await _cartService.GetCartByUserIdAsync(userId);
            if (cart == null)
                return Ok(new ApiResponse<Cart>(
                            true,
                            "Lấy giỏ hàng thành công",
                            cart ?? new Cart { Items = new List<CartItem>() },
                            200
                        ));

            return Ok(new ApiResponse<Cart>(true, "Lấy giỏ hàng thành công", cart, 200));
        }

        /// <summary>Thêm hoặc cập nhật sản phẩm vào giỏ</summary>
        [HttpPost("items")]
        public async Task<IActionResult> AddOrUpdateCartItem([FromBody] AddCartRequestDto item)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Ok(new ApiResponse<object>(false, "Không xác định được người dùng", null, 401));

            if (string.IsNullOrWhiteSpace(item.ProductId) || item.Quantity <= 0)
                return BadRequest(new ApiResponse<object>(false, "Thông tin sản phẩm không hợp lệ", null, 400));

            var result = await _cartService.AddOrUpdateCartItemAsync(userId, item);
            return Ok(new ApiResponse<CartItem>(true, "Thêm hoặc cập nhật sản phẩm vào giỏ thành công", result, 200));
        }

        /// <summary>Xóa một sản phẩm khỏi giỏ</summary>
        [HttpDelete("items/{itemId}")]
        public async Task<IActionResult> RemoveCartItem(string itemId)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Ok(new ApiResponse<object>(false, "Không xác định được người dùng", null, 401));

            if (string.IsNullOrWhiteSpace(itemId))
                return BadRequest(new ApiResponse<object>(false, "Mã sản phẩm không hợp lệ", null, 400));

            var result = await _cartService.RemoveCartItemAsync(userId, itemId);
            if (!result)
                return NotFound(new ApiResponse<object>(false, "Không tìm thấy sản phẩm trong giỏ", null, 404));

            return Ok(new ApiResponse<object>(true, "Xóa sản phẩm khỏi giỏ thành công", null, 200));
        }

        /// <summary>Xóa toàn bộ giỏ hàng của người dùng hiện tại</summary>
        [HttpDelete("me")]
        public async Task<IActionResult> DeleteMyCart()
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Ok(new ApiResponse<object>(false, "Không xác định được người dùng", null, 401));

            var cart = await _cartService.GetCartByUserIdAsync(userId);
            if (cart == null)
                return NotFound(new ApiResponse<object>(false, "Không tìm thấy giỏ hàng", null, 404));

            var result = await _cartService.DeleteCartAsync(cart.Id);
            return Ok(new ApiResponse<object>(true, "Xóa giỏ hàng thành công", null, 200));
        }

        /// <summary>Lấy toàn bộ giỏ hàng (chỉ dành cho Admin)</summary>
        [Authorize(Roles = "Admin")]
        [HttpGet("admin/all")]
        public async Task<IActionResult> GetAllCarts()
        {
            var carts = await _cartService.GetAllCartsAsync();
            return Ok(new ApiResponse<IEnumerable<Cart>>(true, "Lấy danh sách giỏ hàng thành công", carts, 200));
        }
    }
}
