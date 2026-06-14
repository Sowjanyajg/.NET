using FoodOrdering.API.Models;
using FoodOrdering.API.Repositories;

namespace FoodOrdering.API.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repository;

        public CategoryService(ICategoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Category>> GetAllCategoriesAsync()
            => await _repository.GetAllAsync();

        public async Task<Category?> GetCategoryByIdAsync(int id)
            => await _repository.GetByIdAsync(id);

        public async Task<Category> AddCategoryAsync(Category category)
            => await _repository.AddAsync(category);

        public async Task<Category?> UpdateCategoryAsync(int id, Category category)
            => await _repository.UpdateAsync(id, category);

        public async Task<bool> DeleteCategoryAsync(int id)
            => await _repository.DeleteAsync(id);
    }
}