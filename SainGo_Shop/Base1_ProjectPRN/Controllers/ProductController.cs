using Application.Common.Pagination;
using Application.Dtos;
using Application.Dtos.Common;
using Application.Services;
using Domain.Entities.Product;
using Microsoft.AspNetCore.Mvc;

namespace SainGoMart.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class ProductController : Controller
	{
		private readonly IProductService _service;

		public ProductController(IProductService service)
		{
			_service = service;
		}

		[HttpGet]
		public async Task<IActionResult> GetAll()
		{
			var items = await _service.GetAllAsync();
			return Ok(new ApiResponse<IEnumerable<Product>>(true, "Lấy danh sách sản phẩm thành công", items, 200));
		}

		[HttpGet("filter")]
		public async Task<IActionResult> GetFilteredProducts([FromQuery] ProductFilterDto filter)
		{
			var result = await _service.GetFilteredProductsAsync(filter);
			return Ok(new ApiResponse<PagingResult<Product>>(
						   true,
						   "Lấy sản phẩm theo bộ lọc thành công",
						   result,
						   200
					   ));
		}

		[HttpGet("{id}")]
		public async Task<IActionResult> GetById(string id)
		{
			var item = await _service.GetByIdAsync(id);
			if (item == null)
				return Ok(new ApiResponse<Product>(false, "Không tìm thấy sản phẩm", null, 404));

			return Ok(new ApiResponse<Product>(true, "Lấy chi tiết sản phẩm thành công", item, 200));
		}

		//[HttpGet("store/{storeId}")]
		//public async Task<IActionResult> GetByStoreId(string storeId)
		//{
		//	var items = await _service.GetByStoreIdAsync(storeId);
		//	return Ok(new ApiResponse<IEnumerable<Product>>(true, "Lấy sản phẩm theo cửa hàng thành công", items, 200));
		//}

		//[HttpGet("search")]
		//public async Task<IActionResult> Search([FromQuery] string keyword)
		//{
		//	var result = await _service.SearchAsync(keyword);
		//	return Ok(new ApiResponse<IEnumerable<Product>>(true, "Tìm kiếm sản phẩm thành công", result, 200));
		//}

		[HttpGet("featured")]
		public async Task<IActionResult> GetFeatured([FromQuery] int count = 10)
		{
			var result = (await _service.GetFeaturedAsync(count)).ToList();
			return Ok(new ApiResponse<List<Product>>(true, "Lấy sản phẩm nổi bật thành công", result, 200));
		}
		[HttpGet("best-sales")]
		public async Task<IActionResult> GetBestSales([FromQuery] int count = 10)
		{
			var products = (await _service.GetBestSaleProductsAsync(count)).ToList();
			return Ok(new ApiResponse<List<Product>>(true, "Lấy sản phẩm nổi bật thành công", products, 200));
		}



	}
}
