using FoodOrdering.API.DTOs;
using FoodOrdering.API.Models;

namespace FoodOrdering.API.Services
{
    public interface IFoodItemService
    {
        Task<List<FoodItemResponseDto>> GetAllFoodItemsAsync();
        Task<FoodItemResponseDto?>      GetFoodItemByIdAsync(int id);
        Task<FoodItem>                  AddFoodItemAsync(FoodItemCreateDto dto);
        Task<FoodItem?>                 UpdateFoodItemAsync(int id, FoodItemCreateDto dto);
        Task<bool>                      DeleteFoodItemAsync(int id);
        Task<List<FoodItem>>            SearchByNameAsync(string name);
        Task<List<FoodItem>>            GetByCategoryAsync(int categoryId);
    }
}