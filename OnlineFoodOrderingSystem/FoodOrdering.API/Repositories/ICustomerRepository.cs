using FoodOrdering.API.Models;

namespace FoodOrdering.API.Repositories
{
    public interface ICustomerRepository
    {
        Task<List<Customer>> GetAllAsync();
        Task<Customer?>      GetByIdAsync(int id);
        Task<Customer>       AddAsync(Customer customer);
        Task<Customer?>      UpdateAsync(int id, Customer customer);
        Task<bool>           DeleteAsync(int id);
    }
}