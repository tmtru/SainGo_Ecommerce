using Application.Common.Pagination;
using Application.Dtos;
using Application.Dtos.Common;
using Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SainGoMart.Controllers.Admin
{
	[ApiController]
	[Route("api/admin/[controller]")]
	[Authorize(Roles = "Admin")]
	public class AdminUserController : ControllerBase
	{
		private readonly IUserService _userService;

		public AdminUserController(IUserService userService)
		{
			_userService = userService;
		}

		[HttpGet]
		public async Task<IActionResult> GetUsers([FromQuery] UserFilterDto filter)
		{
			var result = await _userService.GetFilteredUsersAsync(filter);
			return Ok(new ApiResponse<PagingResult<UserProfileDto>>(
						true,
						"Lấy danh sách người dùng thành công",
						result,
						200
					));
		}

		[HttpGet("{id}")]
		public async Task<IActionResult> GetUserById(string id)
		{
			var user = await _userService.GetUserDetailAsync(id);
			if (user == null)
			{
				return NotFound(new ApiResponse<UserProfileDto>(
					false,
					"Không tìm thấy người dùng",
					null,
					404
				));
			}

			return Ok(new ApiResponse<UserProfileDto>(
				true,
				"Lấy chi tiết người dùng thành công",
				user,
				200
			));
		}

		[HttpPut("{id}/role")]
		public async Task<IActionResult> SetUserRole(string id, [FromBody] string roleId)
		{
			if (string.IsNullOrWhiteSpace(roleId))
			{
				return BadRequest(new ApiResponse<object>(
					false,
					"Vai trò không hợp lệ",
					null,
					400
				));
			}

			var success = await _userService.SetUserRoleAsync(id, roleId);
			if (!success)
			{
				return NotFound(new ApiResponse<object>(
					false,
					"Không tìm thấy người dùng để đổi vai trò",
					null,
					404
				));
			}

			return Ok(new ApiResponse<object>(
				true,
				"Đã cập nhật vai trò người dùng thành công",
				null,
				200
			));
		}

		[HttpPut("{id}/status")]
		public async Task<IActionResult> SetUserStatus(string id, [FromBody] SetUserStatusDto dto)
		{
			var success = await _userService.SetUserActiveStatusAsync(id, dto.IsActive);
			if (!success)
			{
				return NotFound(new ApiResponse<object>(
					false,
					"Không tìm thấy người dùng để cập nhật trạng thái",
					null,
					404
				));
			}

			string statusMsg = dto.IsActive ? "Mở khóa" : "Khóa";
			return Ok(new ApiResponse<object>(
				true,
				$"{statusMsg} người dùng thành công",
				null,
				200
			));
		}
	}
}
