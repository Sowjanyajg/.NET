using BankLoanManagement.API.Models;

namespace BankLoanManagement.API.Repositories
{
    public interface ICustomerRepository
    {
        Task<List<Customer>> GetAllAsync();
        Task<Customer?>      GetByIdAsync(int id);
        Task<Customer>       AddAsync(Customer customer);
    }
}