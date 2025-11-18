using Application.Dtos.Common;
using Application.Dtos;
using Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Domain.Entities.Information;

namespace SainGoMart.Controllers.Admin
{
	[Route("api/admin/[controller]")]
	[ApiController]
	[Authorize(Roles = "Admin")]
	public class ManageBrandController : ControllerBase
	{
		private readonly IBrandService _brandService;

		public ManageBrandController(IBrandService brandService)
		{
			_brandService = brandService;
		}

		[HttpGet]
		public async Task<IActionResult> GetAll()
		{
			var brands = await _brandService.GetAllAsync();
			return Ok(new ApiResponse<IEnumerable<Brand>>(true, "Lấy danh sách thương hiệu thành công", brands, 200));
		}

		[HttpGet("{id}")]
		public async Task<IActionResult> GetById(string id)
		{
			var brand = await _brandService.GetByIdAsync(id);
			if (brand == null)
				return NotFound(new ApiResponse<Brand>(false, "Không tìm thấy thương hiệu", null, 404));

			return Ok(new ApiResponse<Brand>(true, "Lấy chi tiết thương hiệu thành công", brand, 200));
		}

		[HttpPost]
		public async Task<IActionResult> Create([FromBody] BrandCreateDto dto)
		{
			try
			{
				var created = await _brandService.CreateAsync(dto);
				return CreatedAtAction(nameof(GetById), new { id = created.Id },
					new ApiResponse<Brand>(true, "Tạo thương hiệu thành công", created, 201));
			}
			catch (Exception ex)
			{
				return StatusCode(500, new ApiResponse<object>(false, $"Lỗi khi tạo thương hiệu: {ex.Message}", null, 500));
			}
		}

		[HttpPut("{id}")]
		public async Task<IActionResult> Update(string id, [FromBody] Brand brand)
		{
			if (id != brand.Id)
				return BadRequest(new ApiResponse<Brand>(false, "Id không khớp", null, 400));

			var updated = await _brandService.UpdateAsync(brand);
			if (updated == null)
				return NotFound(new ApiResponse<Brand>(false, "Không tìm thấy thương hiệu để cập nhật", null, 404));

			return Ok(new ApiResponse<Brand>(true, "Cập nhật thương hiệu thành công", updated, 200));
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> Delete(string id)
		{
			var result = await _brandService.DeleteAsync(id);
			if (!result)
				return NotFound(new ApiResponse<object>(false, "Không tìm thấy thương hiệu để xóa", null, 404));

			return Ok(new ApiResponse<object>(true, $"Xóa thương hiệu {id} thành công", null, 200));
		}
	}
}
