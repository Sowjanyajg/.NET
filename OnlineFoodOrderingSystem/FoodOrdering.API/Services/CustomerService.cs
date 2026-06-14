using FoodOrdering.API.DTOs;
using FoodOrdering.API.Models;
using FoodOrdering.API.Repositories;

namespace FoodOrdering.API.Services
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

        public async Task<CustomerResponseDto> AddCustomerAsync(CustomerCreateDto dto)
        {
            var customer = new Customer
            {
                FullName = dto.FullName,
                Email    = dto.Email,
                Phone    = dto.Phone,
                Address  = dto.Address
            };
            var created = await _repository.AddAsync(customer);
            return new CustomerResponseDto
            {
                CustomerId = created.CustomerId,
                FullName   = created.FullName,
                Email      = created.Email,
                Phone      = created.Phone
            };
        }

        public async Task<Customer?> UpdateCustomerAsync(int id, CustomerCreateDto dto)
        {
            var customer = new Customer
            {
                FullName = dto.FullName,
                Email    = dto.Email,
                Phone    = dto.Phone,
                Address  = dto.Address
            };
            return await _repository.UpdateAsync(id, customer);
        }

        public async Task<bool> DeleteCustomerAsync(int id)
            => await _repository.DeleteAsync(id);
    }
}