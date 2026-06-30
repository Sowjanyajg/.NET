using SmartBank.API.Models;
using SmartBank.API.Repositories;

namespace SmartBank.API.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _repository;

        public CustomerService(ICustomerRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Customer>> GetAllCustomersAsync()
            => await _repository.GetAllAsync();

        public async Task<Customer?> GetCustomerByIdAsync(int id)
            => await _repository.GetByIdAsync(id);

        public async Task<Customer> AddCustomerAsync(Customer customer)
            => await _repository.AddAsync(customer);
    }
}