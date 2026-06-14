using FoodOrdering.API.Data;
using FoodOrdering.API.Models;
using Microsoft.EntityFrameworkCore;

namespace FoodOrdering.API.Repositories
{
    public class FoodItemRepository : IFoodItemRepository
    {
        private readonly AppDbContext _context;

        public FoodItemRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<FoodItem>> GetAllAsync()
        {
            return await _context.FoodItems
                .Include(f => f.Category)
                .ToListAsync();
        }

        public async Task<FoodItem?> GetByIdAsync(int id)
        {
            return await _context.FoodItems
                .Include(f => f.Category)
                .FirstOrDefaultAsync(f => f.FoodId == id);
        }

        public async Task<FoodItem> AddAsync(FoodItem foodItem)
        {
            await _context.FoodItems.AddAsync(foodItem);
            await _context.SaveChangesAsync();
            return foodItem;
        }

        public async Task<FoodItem?> UpdateAsync(int id, FoodItem foodItem)
        {
            var existing = await _context.FoodItems.FindAsync(id);
            if (existing == null) return null;

            existing.FoodName    = foodItem.FoodName;
            existing.Price       = foodItem.Price;
            existing.CategoryId  = foodItem.CategoryId;
            existing.IsAvailable = foodItem.IsAvailable;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var foodItem = await _context.FoodItems.FindAsync(id);
            if (foodItem == null) return false;

            _context.FoodItems.Remove(foodItem);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<FoodItem>> SearchByNameAsync(string name)
        {
            return await _context.FoodItems
                .Include(f => f.Category)
                .Where(f => f.FoodName.Contains(name))
                .ToListAsync();
        }

        public async Task<List<FoodItem>> GetByCategoryAsync(int categoryId)
        {
            return await _context.FoodItems
                .Include(f => f.Category)
                .Where(f => f.CategoryId == categoryId)
                .ToListAsync();
        }
    }
}