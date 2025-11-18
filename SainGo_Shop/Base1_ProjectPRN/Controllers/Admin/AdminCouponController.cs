using Application.Dtos.Common;
using Application.Dtos;
using Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Domain.Entities.Coupon;

namespace SainGoMart.Controllers.Admin
{
	[ApiController]
	[Route("api/admin/[controller]")]
	[Authorize(Roles = "Admin")]
	public class AdminCouponController : ControllerBase
	{
		private readonly ICouponService _couponService;

		public AdminCouponController(ICouponService couponService)
		{
			_couponService = couponService;
		}

		[HttpPost]
		public async Task<IActionResult> Create([FromBody] CouponDto dto)
		{
			var created = await _couponService.CreateCouponAsync(dto);
			return CreatedAtAction(nameof(GetById), new { id = created.Id },
				new ApiResponse<Coupon>(true, "Tạo mã giảm giá thành công", created, 201));
		}

		[HttpPut("{id}")]
		public async Task<IActionResult> Update(string id, [FromBody] CouponDto dto)
		{
			if (id != dto.Id)
				return BadRequest(new ApiResponse<CouponDto>(false, "ID không khớp", null, 400));

			var updated = await _couponService.UpdateCouponAsync(dto);
			return Ok(new ApiResponse<Coupon>(true, "Cập nhật mã giảm giá thành công", updated, 200));
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> Delete(string id)
		{
			var result = await _couponService.DeleteCouponAsync(id);
			if (!result)
				return NotFound(new ApiResponse<object>(false, "Không tìm thấy mã giảm giá", null, 404));

			return Ok(new ApiResponse<object>(true, "Xoá mã giảm giá thành công", null, 200));
		}

		[HttpGet("{id}")]
		public async Task<IActionResult> GetById(string id)
		{
			var coupon = await _couponService.GetByIdAsync(id);
			if (coupon == null)
				return NotFound(new ApiResponse<CouponDto>(false, "Không tìm thấy mã giảm giá", null, 404));

			return Ok(new ApiResponse<Coupon>(true, "Lấy thông tin mã giảm giá", coupon, 200));
		}

		[HttpGet]
		public async Task<IActionResult> GetAll()
		{
			var coupons = await _couponService.GetAllCouponsForAdminAsync();
			return Ok(new ApiResponse<List<Coupon>>(true, "Lấy danh sách mã giảm giá thành công", coupons, 200));
		}
	}
}
