using Application.Dtos.Common;
using Application.Services;
using Domain.Entities.Settings;
using Microsoft.AspNetCore.Mvc;

namespace SainGoMart.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class BannerController : ControllerBase
	{
		private readonly IBannerService _bannerService;

		public BannerController(IBannerService bannerService)
		{
			_bannerService = bannerService;
		}

		[HttpGet]
		public async Task<IActionResult> GetActiveBanners()
		{
			var banners = await _bannerService.GetAllAsync();
			return Ok(new ApiResponse<List<Banner>>(true, "Lấy banner đang hiển thị", banners, 200));
		}
	}
}
