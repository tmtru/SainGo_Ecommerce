using Application.Dtos.Common;
using Application.Services;
using Domain.Entities.Information;
using Microsoft.AspNetCore.Mvc;

namespace SainGoMart.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class BrandController : ControllerBase
	{
		private readonly IBrandService _brandService;

		public BrandController(IBrandService brandService)
		{
			_brandService = brandService;
		}

		// GET: /api/brand
		[HttpGet]
		public async Task<IActionResult> GetPublicBrands()
		{
			var brands = await _brandService.GetAllAsync();

			// Lọc những brand đang active mới hiển thị cho khách hàng
			var publicBrands = brands.Where(b => b.IsActive == true).ToList();

			return Ok(new ApiResponse<IEnumerable<Brand>>(true, "Lấy thương hiệu thành công", publicBrands, 200));
		}

		// GET: /api/brand/{id}
		[HttpGet("{id}")]
		public async Task<IActionResult> GetBrandById(string id)
		{
			var brand = await _brandService.GetByIdAsync(id);
			if (brand == null || brand.IsActive != true)
				return NotFound(new ApiResponse<Brand>(false, "Không tìm thấy thương hiệu", null, 404));

			return Ok(new ApiResponse<Brand>(true, "Lấy thương hiệu thành công", brand, 200));
		}
	}
}
