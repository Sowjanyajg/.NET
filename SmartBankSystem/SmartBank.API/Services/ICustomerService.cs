using SmartBank.API.Models;

namespace SmartBank.API.Services
{
    public interface ICustomerService
    {
        Task<List<Customer>> GetAllCustomersAsync();
        Task<Customer?>      GetCustomerByIdAsync(int id);
        Task<Customer>       AddCustomerAsync(Customer customer);
    }
}