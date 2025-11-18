using Application.Dtos;
using Application.Dtos.Common;
using Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace SainGoMart.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserController(IUserService userService, IHttpContextAccessor accessor)
        {
            _userService = userService;
            _httpContextAccessor = accessor;
        }

        private string? GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier);


        [HttpGet("me")]
        public async Task<IActionResult> GetProfile()
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Ok(new ApiResponse<object>(false, "Không xác định được người dùng", null, 401));

            var profile = await _userService.GetProfileAsync(userId);
            if (profile is null)
                return NotFound(new ApiResponse<object>(false, "Không tìm thấy thông tin người dùng", null, 404));

            return Ok(new ApiResponse<UserProfileDto>(true, "Lấy thông tin người dùng thành công", profile, 200));
        }


        [HttpPut("me")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateUserProfileDto dto)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Ok(new ApiResponse<object>(false, "Không xác định được người dùng", null, 401));

            var success = await _userService.UpdateProfileAsync(userId, dto);
            if (!success)
                return NotFound(new ApiResponse<object>(false, "Không tìm thấy người dùng để cập nhật", null, 404));

            return Ok(new ApiResponse<object>(true, "Cập nhật thông tin thành công", null, 200));
        }

		[Authorize(Roles = "Admin")]
		[HttpGet("{userId}")]
		public async Task<IActionResult> GetUserById(string userId)
		{
			if (string.IsNullOrEmpty(userId))
				return BadRequest(new ApiResponse<object>(false, "Thiếu userId", null, 400));

			var profile = await _userService.GetProfileAsync(userId);
			if (profile is null)
				return NotFound(new ApiResponse<object>(false, "Không tìm thấy người dùng", null, 404));

			return Ok(new ApiResponse<UserProfileDto>(true, "Lấy thông tin người dùng thành công", profile, 200));
		}
	}
}
