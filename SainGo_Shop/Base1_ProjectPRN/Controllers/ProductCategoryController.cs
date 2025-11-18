using Application.Common.Pagination;
using Application.Dtos.Common;
using Application.Services;
using Domain.Entities.Product;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace SainGoMart.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class ProductCategoryController : ControllerBase
	{
		private readonly IProductCategoryService _service;

		public ProductCategoryController(IProductCategoryService service)
		{
			_service = service;
		}

        // 🔹 GET: api/ProductCategory/main
        [HttpGet("main")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<IEnumerable<ProductMainCategory>>>> GetAllMainCategories()
        {
            var categories = await _service.GetAllMainCategoriesAsync();
            return Ok(new ApiResponse<IEnumerable<ProductMainCategory>>(
                true,
                "Lấy danh sách category chính thành công",
                categories,
                200
            ));
        }

        // 🔹 GET: api/ProductCategory/main/{id}
        [HttpGet("main/{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<ProductMainCategory>>> GetMainCategoryById(string id)
        {
            var category = await _service.GetMainCategoryByIdAsync(id);

            if (category == null)
                return NotFound(new ApiResponse<ProductMainCategory>(false, "Không tìm thấy category chính", null, 404));

            return Ok(new ApiResponse<ProductMainCategory>(
                true,
                "Lấy category chính theo ID thành công",
                category,
                200
            ));
        }

        // 🔹 GET: api/ProductCategory/sub?mainCategoryId={id}
        [HttpGet("sub")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<IEnumerable<ProductSubCategory>>>> GetSubCategoriesByMain(string mainCategoryId)
        {
            var subcategories = await _service.GetSubCategoriesByMainIdAsync(mainCategoryId);
            return Ok(new ApiResponse<IEnumerable<ProductSubCategory>>(
                true,
                "Lấy danh sách category phụ theo category chính thành công",
                subcategories,
                200
            ));
        }

        // 🔹 GET: api/ProductCategory/sub/{id}
        [HttpGet("sub/{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<ProductSubCategory>>> GetSubCategoryById(string id)
        {
            var sub = await _service.GetSubCategoryByIdAsync(id);

            if (sub == null)
                return NotFound(new ApiResponse<ProductSubCategory>(false, "Không tìm thấy category phụ", null, 404));

            return Ok(new ApiResponse<ProductSubCategory>(
                true,
                "Lấy category phụ theo ID thành công",
                sub,
                200
            ));
        }
    }
}
