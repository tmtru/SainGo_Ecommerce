using Application.Dtos.Common;
using Application.Dtos;
using Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Domain.Entities.Coupon;
using System.Security.Claims;

namespace SainGoMart.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	[Authorize]
	public class UserCouponController : ControllerBase
	{
		private readonly ICouponService _couponService;

		public UserCouponController(ICouponService couponService)
		{
			_couponService = couponService;
		}
		private string? GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier);

		[HttpPost("apply")]
		public async Task<IActionResult> ApplyCoupon([FromBody] ApplyCouponDto dto)
		{
			var userId = GetUserId();
			if (string.IsNullOrEmpty(userId))
				return Ok(new ApiResponse<object>(false, "Không xác định được người dùng", null, 401));

			var discount = await _couponService.CheckCouponAsync(dto.Code, dto.OrderAmount, userId);
			return Ok(new ApiResponse<decimal>(true, "Áp dụng mã giảm giá thành công", discount, 200));
		}
	}
}
