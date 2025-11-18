using Application.Dtos;
using Application.Dtos.Common;
using Application.Services;
using Domain.Entities.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace SainGoMart.Controllers
{

	[Authorize]
	[Route("api/[controller]")]
	[ApiController]
	public class UserAddressController : ControllerBase
	{
		private readonly IUserAddressService _userAddressService;

		public UserAddressController(IUserAddressService userAddressService)
		{
			_userAddressService = userAddressService;
		}

		private string? GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier);

		[HttpGet("me")]
		public async Task<IActionResult> GetMyAddresses()
		{
			var userId = GetUserId();
			if (string.IsNullOrEmpty(userId))
				return Unauthorized(new ApiResponse<object>(false, "Không xác định được người dùng", null, 401));

			var addresses = await _userAddressService.GetAddressesByUserIdAsync(userId);
			return Ok(new ApiResponse<List<UserAddress>>(true, "Lấy danh sách địa chỉ thành công", addresses, 200));
		}

		[HttpGet("me/default")]
		public async Task<IActionResult> GetMyDefaultAddress()
		{
			var userId = GetUserId();
			if (string.IsNullOrEmpty(userId))
				return Unauthorized(new ApiResponse<object>(false, "Không xác định được người dùng", null, 401));

			var address = await _userAddressService.GetDefaultAddressAsync(userId);
			if (address == null)
				return Ok(new ApiResponse<object>(false, "Chưa có địa chỉ mặc định", null, 200));

			return Ok(new ApiResponse<UserAddress>(true, "Lấy địa chỉ mặc định thành công", address, 200));
		}


		[HttpPost]
		public async Task<IActionResult> AddAddress([FromBody] UserAddressDto address)
		{
			var userId = GetUserId();
			if (string.IsNullOrEmpty(userId))
				return Unauthorized(new ApiResponse<object>(false, "Không xác định được người dùng", null, 401));

			address.UserId = userId;
			var created = await _userAddressService.AddAddressAsync(address);
			return Ok(new ApiResponse<UserAddress>(true, "Thêm địa chỉ thành công", created, 201));
		}


		[HttpPut("{id}")]
		public async Task<IActionResult> UpdateAddress(string id, [FromBody] UserAddressDto address)
		{
			var userId = GetUserId();
			if (string.IsNullOrEmpty(userId))
				return Unauthorized(new ApiResponse<object>(false, "Không xác định được người dùng", null, 401));

			if (id != address.Id)
				return BadRequest(new ApiResponse<object>(false, "Id không khớp", null, 400));

			address.UserId = userId;
			var updated = await _userAddressService.UpdateAddressAsync(address);
			return Ok(new ApiResponse<UserAddress>(true, "Cập nhật địa chỉ thành công", updated, 200));
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteAddress(string id)
		{
			var userId = GetUserId();
			if (string.IsNullOrEmpty(userId))
				return Unauthorized(new ApiResponse<object>(false, "Không xác định được người dùng", null, 401));

			var result = await _userAddressService.DeleteAddressAsync(id);
			if (!result)
				return NotFound(new ApiResponse<object>(false, "Không tìm thấy địa chỉ", null, 404));

			return Ok(new ApiResponse<object>(true, "Xóa địa chỉ thành công", null, 200));
		}

		[HttpPost("me/set-default/{addressId}")]
		public async Task<IActionResult> SetDefaultAddress(string addressId)
		{
			var userId = GetUserId();
			if (string.IsNullOrEmpty(userId))
				return Ok(new ApiResponse<object>(false, "Không xác định được người dùng", null, 401));

			await _userAddressService.SetDefaultAddressAsync(userId, addressId);
			return Ok(new ApiResponse<object>(true, "Cập nhật địa chỉ mặc định thành công.", null, 200));
		}

	}

}
