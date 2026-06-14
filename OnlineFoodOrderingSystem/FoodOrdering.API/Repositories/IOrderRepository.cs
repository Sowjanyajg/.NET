using FoodOrdering.API.Models;

namespace FoodOrdering.API.Repositories
{
    public interface IOrderRepository
    {
        Task<List<Order>> GetAllAsync();
        Task<Order?>      GetByIdAsync(int id);
        Task<Order>       AddAsync(Order order);
        Task<Order?>      UpdateStatusAsync(int id, string status);
    }
}