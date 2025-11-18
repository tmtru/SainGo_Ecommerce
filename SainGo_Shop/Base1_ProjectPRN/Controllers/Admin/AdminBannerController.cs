using Application.Dtos;
using Application.Dtos.Common;
using Application.Services;
using Domain.Entities.Settings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SainGoMart.Controllers.Admin
{
	[ApiController]
	[Route("api/admin/[controller]")]
	[Authorize(Roles = "Admin")]
	public class AdminBannerController : ControllerBase
	{
		private readonly IBannerService _bannerService;

		public AdminBannerController(IBannerService bannerService)
		{
			_bannerService = bannerService;
		}

		[HttpPost]
		public async Task<IActionResult> CreateBanner([FromBody] CreateOrUpdateBannerDto banner)
		{
			var result = await _bannerService.CreateBannerAsync(banner);
			return CreatedAtAction(nameof(GetById), new { id = result.Id },
				new ApiResponse<Banner>(true, "Tạo banner thành công", result, 201));
		}

		[HttpPut("{id}")]
		public async Task<IActionResult> UpdateBanner(string id, [FromBody] CreateOrUpdateBannerDto banner)
		{
			if (id != banner.Id)
				return BadRequest(new ApiResponse<Banner>(false, "ID không khớp", null, 400));

			var updated = await _bannerService.UpdateBannerAsync(banner);
			return Ok(new ApiResponse<Banner>(true, "Cập nhật banner thành công", updated, 200));
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteBanner(string id)
		{
			var success = await _bannerService.DeleteBannerAsync(id);
			return Ok(new ApiResponse<object>(true, "Xóa banner thành công", null, 200));
		}

		[HttpGet("{id}")]
		public async Task<IActionResult> GetById(string id)
		{
			var banner = await _bannerService.GetByIdAsync(id);
			return Ok(new ApiResponse<Banner>(true, "Lấy banner theo ID", banner, 200));
		}

		[HttpGet]
		public async Task<IActionResult> GetAll()
		{
			var list = await _bannerService.GetAllAsync();
			return Ok(new ApiResponse<List<Banner>>(true, "Lấy tất cả banner (kể cả ẩn)", list, 200));
		}
	}
}
