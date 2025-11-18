//using Application.Dtos;
//using Application.Services;
//using Domain.Entities.Food;
//using Microsoft.AspNetCore.Mvc;

//[Route("api/[controller]")]
//[ApiController]
//public class FoodItemController : ControllerBase
//{
//    private readonly IFoodItemService _service;

//    public FoodItemController(IFoodItemService service)
//    {
//        _service = service;
//    }

//    [HttpGet]
//    public async Task<IActionResult> GetAll()
//    {
//        var items = await _service.GetAllAsync();
//        return Ok(new ApiResponse<IEnumerable<FoodItem>>(true, "Lấy danh sách món ăn thành công", items, 200));
//    }

//    [HttpGet("{id}")]
//    public async Task<IActionResult> GetById(string id)
//    {
//        var item = await _service.GetByIdAsync(id);
//        if (item == null)
//            return Ok(new ApiResponse<FoodItem>(false, "Không tìm thấy món ăn", null, 404)); // ❗ StatusCode nội bộ

//        return Ok(new ApiResponse<FoodItem>(true, "Lấy chi tiết món ăn thành công", item, 200));
//    }

//    [HttpGet("restaurant/{restaurantId}")]
//    public async Task<IActionResult> GetByRestaurantId(string restaurantId)
//    {
//        var items = await _service.GetByRestaurantIdAsync(restaurantId);
//        return Ok(new ApiResponse<IEnumerable<FoodItem>>(true, "Lấy món ăn theo nhà hàng thành công", items, 200));
//    }

//    [HttpPost]
//    public async Task<IActionResult> Create([FromBody] FoodItem item)
//    {
//        await _service.AddAsync(item);
//        return Ok(new ApiResponse<FoodItem>(true, "Tạo món ăn thành công", item, 201));
//    }

//    [HttpPut("{id}")]
//    public async Task<IActionResult> Update(string id, [FromBody] FoodItem item)
//    {
//        if (id != item.Id)
//            return Ok(new ApiResponse<FoodItem>(false, "Id không khớp", null, 400));

//        await _service.UpdateAsync(item);
//        return Ok(new ApiResponse<FoodItem>(true, "Cập nhật món ăn thành công", item, 200));
//    }

//    [HttpDelete("{id}")]
//    public async Task<IActionResult> Delete(string id)
//    {
//        await _service.DeleteAsync(id);
//        return Ok(new ApiResponse<object>(true, $"Xóa món ăn {id} thành công", null, 200));
//    }

//    [HttpGet("search")]
//    public async Task<IActionResult> Search([FromQuery] string keyword)
//    {
//        var result = await _service.SearchAsync(keyword);
//        return Ok(new ApiResponse<IEnumerable<FoodItem>>(true, "Tìm kiếm thành công", result, 200));
//    }
//}
