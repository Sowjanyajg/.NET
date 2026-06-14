using FoodOrdering.API.Models;

namespace FoodOrdering.API.Repositories
{
    public interface IFoodItemRepository
    {
        Task<List<FoodItem>> GetAllAsync();
        Task<FoodItem?>      GetByIdAsync(int id);
        Task<FoodItem>       AddAsync(FoodItem foodItem);
        Task<FoodItem?>      UpdateAsync(int id, FoodItem foodItem);
        Task<bool>           DeleteAsync(int id);
        Task<List<FoodItem>> SearchByNameAsync(string name);
        Task<List<FoodItem>> GetByCategoryAsync(int categoryId);
    }
}