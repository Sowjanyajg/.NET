using FoodOrdering.API.DTOs;
using FoodOrdering.API.Models;
using FoodOrdering.API.Repositories;

namespace FoodOrdering.API.Services
{
    public class FoodItemService : IFoodItemService
    {
        private readonly IFoodItemRepository _repository;

        public FoodItemService(IFoodItemRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<FoodItemResponseDto>> GetAllFoodItemsAsync()
        {
            var items = await _repository.GetAllAsync();
            return items.Select(f => new FoodItemResponseDto
            {
                FoodId       = f.FoodId,
                FoodName     = f.FoodName,
                Price        = f.Price,
                CategoryName = f.Category?.CategoryName ?? "",
                IsAvailable  = f.IsAvailable
            }).ToList();
        }

        public async Task<FoodItemResponseDto?> GetFoodItemByIdAsync(int id)
        {
            var f = await _repository.GetByIdAsync(id);
            if (f == null) return null;
            return new FoodItemResponseDto
            {
                FoodId       = f.FoodId,
                FoodName     = f.FoodName,
                Price        = f.Price,
                CategoryName = f.Category?.CategoryName ?? "",
                IsAvailable  = f.IsAvailable
            };
        }

        public async Task<FoodItem> AddFoodItemAsync(FoodItemCreateDto dto)
        {
            var foodItem = new FoodItem
            {
                FoodName    = dto.FoodName,
                Price       = dto.Price,
                CategoryId  = dto.CategoryId,
                IsAvailable = dto.IsAvailable
            };
            return await _repository.AddAsync(foodItem);
        }

        public async Task<FoodItem?> UpdateFoodItemAsync(int id, FoodItemCreateDto dto)
        {
            var foodItem = new FoodItem
            {
                FoodName    = dto.FoodName,
                Price       = dto.Price,
                CategoryId  = dto.CategoryId,
                IsAvailable = dto.IsAvailable
            };
            return await _repository.UpdateAsync(id, foodItem);
        }

        public async Task<bool> DeleteFoodItemAsync(int id)
            => await _repository.DeleteAsync(id);

        public async Task<List<FoodItem>> SearchByNameAsync(string name)
            => await _repository.SearchByNameAsync(name);

        public async Task<List<FoodItem>> GetByCategoryAsync(int categoryId)
            => await _repository.GetByCategoryAsync(categoryId);
    }
}