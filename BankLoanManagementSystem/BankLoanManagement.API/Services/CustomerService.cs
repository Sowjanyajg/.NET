using BankLoanManagement.API.DTOs;
using BankLoanManagement.API.Models;
using BankLoanManagement.API.Repositories;

namespace BankLoanManagement.API.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _repository;

        public CustomerService(ICustomerRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Customer>> GetCustomersAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Customer?> GetCustomerByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<CustomerResponseDto> AddCustomerAsync(CustomerCreateDto dto)
        {
            var customer = new Customer
            {
                FullName     = dto.FullName,
                Email        = dto.Email,
                MobileNumber = dto.MobileNumber,
                Address      = dto.Address,
                PANNumber    = dto.PANNumber,
                AnnualIncome = dto.AnnualIncome
            };

            var created = await _repository.AddAsync(customer);

            return new CustomerResponseDto
            {
                CustomerId   = created.CustomerId,
                FullName     = created.FullName,
                Email        = created.Email,
                AnnualIncome = created.AnnualIncome
            };
        }
    }
}