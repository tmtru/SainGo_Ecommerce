//using Application.Common.CustomException;
//using Application.Repositories;
//using Domain.Entities.Food;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Application.Services
//{
//    public class FoodItemService : IFoodItemService
//    {
//        private readonly IFoodItemRepository _repo;

//        public FoodItemService(IFoodItemRepository repo)
//        {
//            _repo = repo;
//        }

//        public async Task<IEnumerable<FoodItem>> GetAllAsync()
//        {
//            return await _repo.GetAllAsync();
//        }

//        public async Task<FoodItem?> GetByIdAsync(string id)
//        {
//            if (string.IsNullOrWhiteSpace(id))
//                throw new AppException("Id không được để trống", 400);

//            return await _repo.GetByIdAsync(id);
//        }

//        public async Task<IEnumerable<FoodItem>> GetByRestaurantIdAsync(string restaurantId)
//        {
//            if (string.IsNullOrWhiteSpace(restaurantId))
//                throw new AppException("Mã nhà hàng không hợp lệ", 400);

//            return await _repo.GetByRestaurantIdAsync(restaurantId);
//        }

//        public async Task AddAsync(FoodItem foodItem)
//        {
//            if (foodItem == null)
//                throw new AppException("Dữ liệu món ăn không được để trống", 400);

//            ValidateFoodItem(foodItem);

//            var items = await _repo.GetByRestaurantIdAsync(foodItem.RestaurantId);
//            bool nameExists = items.Any(i => i.Name.Equals(foodItem.Name, StringComparison.OrdinalIgnoreCase));
//            if (nameExists)
//                throw new AppException($"Tên món '{foodItem.Name}' đã tồn tại trong nhà hàng.", 409);

//            await _repo.AddAsync(foodItem);
//        }

//        public async Task UpdateAsync(FoodItem foodItem)
//        {
//            if (foodItem == null)
//                throw new AppException("Dữ liệu món ăn không được để trống", 400);

//            ValidateFoodItem(foodItem);

//            var existing = await _repo.GetByIdAsync(foodItem.Id);
//            if (existing == null)
//                throw new AppException($"Không tìm thấy món ăn với ID {foodItem.Id}", 404);

//            var items = await _repo.GetByRestaurantIdAsync(foodItem.RestaurantId);
//            bool nameExists = items.Any(i => i.Id != foodItem.Id && i.Name.Equals(foodItem.Name, StringComparison.OrdinalIgnoreCase));
//            if (nameExists)
//                throw new AppException($"Tên món '{foodItem.Name}' đã tồn tại trong nhà hàng.", 409);

//            await _repo.UpdateAsync(foodItem);
//        }

//        public async Task DeleteAsync(string id)
//        {
//            if (string.IsNullOrWhiteSpace(id))
//                throw new AppException("Id không hợp lệ", 400);

//            var existing = await _repo.GetByIdAsync(id);
//            if (existing == null)
//                throw new AppException($"Không tìm thấy món ăn với ID {id}", 404);

//            await _repo.DeleteAsync(id);
//        }

//        public async Task<IEnumerable<FoodItem>> SearchAsync(string keyword)
//        {
//            if (string.IsNullOrWhiteSpace(keyword))
//                throw new AppException("Từ khoá tìm kiếm không hợp lệ", 400);

//            return await _repo.SearchAsync(keyword);
//        }

//        private void ValidateFoodItem(FoodItem item)
//        {
//            if (string.IsNullOrWhiteSpace(item.Name))
//                throw new AppException("Tên món ăn không được để trống", 400);

//            if (string.IsNullOrWhiteSpace(item.RestaurantId))
//                throw new AppException("Phải có nhà hàng gắn với món ăn", 400);

//            if (item.BasePrice <= 0)
//                throw new AppException("Giá gốc phải lớn hơn 0", 400);

//            if (item.SalePrice.HasValue && item.SalePrice > item.BasePrice)
//                throw new AppException("Giá khuyến mãi không được lớn hơn giá gốc", 400);

//            if (item.PreparationTime < 0)
//                throw new AppException("Thời gian chuẩn bị không hợp lệ", 400);
//        }
//    }
//}
