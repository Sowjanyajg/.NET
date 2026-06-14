using FoodOrdering.API.Models;

namespace FoodOrdering.API.Services
{
    public interface ICategoryService
    {
        Task<List<Category>> GetAllCategoriesAsync();
        Task<Category?>      GetCategoryByIdAsync(int id);
        Task<Category>       AddCategoryAsync(Category category);
        Task<Category?>      UpdateCategoryAsync(int id, Category category);
        Task<bool>           DeleteCategoryAsync(int id);
    }
}