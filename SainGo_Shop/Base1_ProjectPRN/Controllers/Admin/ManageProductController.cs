using Application.Common.Pagination;
using Application.Dtos.Common;
using Application.Dtos;
using Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Domain.Entities.Product;
using Domain.Entities.Inventory;

namespace SainGoMart.Controllers.Admin
{

    [Route("api/admin/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class ManageProductController : ControllerBase
    {
        private readonly IProductService _service;

        public ManageProductController(IProductService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var items = await _service.GetAllForAdminAsync();
            return Ok(new ApiResponse<IEnumerable<Product>>(true, "Lấy danh sách sản phẩm thành công", items, 200));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null)
                return Ok(new ApiResponse<Product>(false, "Không tìm thấy sản phẩm", null, 404));

            return Ok(new ApiResponse<Product>(true, "Lấy chi tiết sản phẩm thành công", item, 200));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
        {
            try
            {
                var created = await _service.CreateProductAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = created.Id },
                    new ApiResponse<Product>(true, "Tạo sản phẩm thành công", created, 201));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<object>(false, $"Lỗi khi tạo sản phẩm: {ex.Message}", null, 500));
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] UpdateProductDto product)
        {
            if (id != product.Id)
                return Ok(new ApiResponse<Product>(false, "Id không khớp", null, 400));

            var updated = await _service.UpdateAsync(product);
            if (updated == null)
                return Ok(new ApiResponse<Product>(false, "Không tìm thấy sản phẩm để cập nhật", null, 404));

            return Ok(new ApiResponse<Product>(true, "Cập nhật sản phẩm thành công", updated, 200));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var result = await _service.DeleteAsync(id);
            if (!result)
                return Ok(new ApiResponse<object>(false, $"Không tìm thấy sản phẩm để xóa", null, 404));

            return Ok(new ApiResponse<object>(true, $"Xóa sản phẩm {id} thành công", null, 200));
        }

        //[HttpGet("search")]
        //public async Task<IActionResult> Search([FromQuery] string keyword)
        //{
        //    var result = await _service.SearchAsync(keyword);
        //    return Ok(new ApiResponse<IEnumerable<Product>>(true, "Tìm kiếm sản phẩm thành công", result, 200));
        //}

        [HttpGet("filter")]
        public async Task<IActionResult> GetFiltered([FromQuery] ProductFilterDto filter)
        {
            var result = await _service.GetFilteredProductsForAdminAsync(filter);
            return Ok(new ApiResponse<PagingResult<Product>>(true, "Lọc sản phẩm thành công", result, 200));
        }

        //[HttpGet("store/{storeId}")]
        //public async Task<IActionResult> GetByStoreId(string storeId)
        //{
        //    var items = await _service.GetByStoreIdAsync(storeId);
        //    return Ok(new ApiResponse<IEnumerable<Product>>(true, "Lấy sản phẩm theo cửa hàng thành công", items, 200));
        //}

		[HttpPost("{productId}/inventory")]
		public async Task<IActionResult> AddInventoryToProduct(string productId, [FromBody] AddInventoryDto dto)
		{
			dto.ProductId = productId;
			var inventory = await _service.AddInventoryToExistingProductAsync(dto);
			return Ok(new ApiResponse<Inventory>(true, "Đã thêm tồn kho mới cho sản phẩm.", inventory, 200));
		}

        [HttpPost("featured")]
        public async Task<IActionResult> SetFeaturedProducts([FromBody] string productId, bool isFeatured)
		{
			var result = await _service.UpdateIsFeaturedAsync(productId, isFeatured);
			if (result)
			{
				return Ok(new ApiResponse<object>(true, "Đã cập nhật sản phẩm nổi bật thành công.", null, 200));
			}
			return BadRequest(new ApiResponse<object>(false, "Cập nhật sản phẩm nổi bật thất bại.", null, 400));
		}

        [HttpPost("status")]
		public async Task<IActionResult> UpdateProductStatus([FromBody] string productId, bool status)
		{
			var result = await _service.UpdateStatusAsync(productId, status);
			if (result)
			{
				return Ok(new ApiResponse<object>(true, "Đã cập nhật trạng thái sản phẩm thành công.", null, 200));
			}
			return BadRequest(new ApiResponse<object>(false, "Cập nhật trạng thái sản phẩm thất bại.", null, 400));
		}

	}
}
