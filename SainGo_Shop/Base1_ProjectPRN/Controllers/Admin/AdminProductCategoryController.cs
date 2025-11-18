using Application.Dtos;
using Application.Dtos.Common;
using Application.Services;
using Domain.Entities.Product;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SainGoMart.Controllers.Admin
{
	[ApiController]
	[Route("api/admin/[controller]")]
	[Authorize(Roles = "Admin")]
	public class AdminProductCategoryController : ControllerBase
	{
		private readonly IProductCategoryService _service;

		public AdminProductCategoryController(IProductCategoryService service)
		{
			_service = service;
		}


		[HttpPost("main")]
		public async Task<IActionResult> CreateMainCategory([FromBody] CreateOrUpdateCategoryDto dto)
		{
			var created = await _service.CreateMainCategoryAsync(dto);
			return Ok(
				new ApiResponse<ProductMainCategory>(true, "Tạo danh mục chính thành công", created, 201));
		}

		[HttpPut("main/{id}")]
		public async Task<IActionResult> UpdateMainCategory(string id, [FromBody] CreateOrUpdateCategoryDto dto)
		{
			if (id != dto.Id)
				return Ok(new ApiResponse<ProductMainCategory>(false, "ID không khớp", null, 400));

			var updated = await _service.UpdateMainCategoryAsync(dto);
			return Ok(new ApiResponse<ProductMainCategory>(true, "Cập nhật danh mục chính thành công", updated, 200));
		}

		[HttpDelete("main/{id}")]
		public async Task<IActionResult> DeleteMainCategory(string id)
		{
			var result = await _service.DeleteMainCategoryAsync(id);
			return Ok(new ApiResponse<object>(true, "Xoá danh mục chính thành công", null, 200));
		}

		[HttpPost("sub")]
		public async Task<IActionResult> CreateSubCategory([FromBody] SubCategoryDto dto)
		{
			var created = await _service.CreateSubCategoryAsync(dto);
			return CreatedAtAction(nameof(GetSubCategoryById), new { id = created.Id },
				new ApiResponse<ProductSubCategory>(true, "Tạo danh mục phụ thành công", created, 201));
		}

		[HttpPut("sub/{id}")]
		public async Task<IActionResult> UpdateSubCategory(string id, [FromBody] SubCategoryDto dto)
		{
			if (id != dto.Id)
				return BadRequest(new ApiResponse<ProductSubCategory>(false, "ID không khớp", null, 400));

			var updated = await _service.UpdateSubCategoryAsync(dto);
			return Ok(new ApiResponse<ProductSubCategory>(true, "Cập nhật danh mục phụ thành công", updated, 200));
		}

		[HttpDelete("sub/{id}")]
		public async Task<IActionResult> DeleteSubCategory(string id)
		{
			var result = await _service.DeleteSubCategoryAsync(id);
			return Ok(new ApiResponse<object>(true, "Xoá danh mục phụ thành công", null, 200));
		}

		[HttpGet("main")]
		public async Task<IActionResult> GetMainCategoríe()
		{
			var category = await _service.GetAllMainCategoriesForAdminAsync();
			return Ok(new ApiResponse<List<ProductMainCategory>>(true, "Lấy danh mục chính", category.ToList(), 200));
		}
		[HttpGet("main/{id}")]
		public async Task<IActionResult> GetMainCategoryById(string id)
		{
			var category = await _service.GetMainCategoryByIdAsync(id);
			return Ok(new ApiResponse<ProductMainCategory>(true, "Lấy danh mục chính", category, 200));
		}
		[HttpGet("sub/{id}")]
		public async Task<IActionResult> GetSubCategoryById(string id)
		{
			var sub = await _service.GetSubCategoryByIdAsync(id);
			return Ok(new ApiResponse<ProductSubCategory>(true, "Lấy danh mục phụ", sub, 200));
		}


	}
}
