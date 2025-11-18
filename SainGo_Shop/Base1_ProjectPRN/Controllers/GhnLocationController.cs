using Application.Services.OrderServices;
using Microsoft.AspNetCore.Mvc;

namespace SainGoMart.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class GhnLocationController : ControllerBase
	{
		private readonly IShippingProvider _ghnService;

		public GhnLocationController(IShippingProvider ghnService)
		{
			_ghnService = ghnService;
		}

		/// <summary>Danh sách tỉnh/thành</summary>
		[HttpGet("provinces")]
		public async Task<IActionResult> GetProvinces()
		{
			var data = await _ghnService.GetProvincesAsync();
			return Ok(new { success = true, data });
		}

		/// <summary>Danh sách quận/huyện theo tỉnh</summary>
		[HttpGet("districts")]
		public async Task<IActionResult> GetDistricts([FromQuery] int provinceId)
		{
			var data = await _ghnService.GetDistrictsAsync(provinceId);
			return Ok(new { success = true, data });
		}

		/// <summary>Danh sách phường/xã theo quận</summary>
		[HttpGet("wards")]
		public async Task<IActionResult> GetWards([FromQuery] int districtId)
		{
			var data = await _ghnService.GetWardsAsync(districtId);
			return Ok(new { success = true, data });
		}
	}
}
