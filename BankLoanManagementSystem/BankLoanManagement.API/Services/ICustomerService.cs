using BankLoanManagement.API.DTOs;
using BankLoanManagement.API.Models;

namespace BankLoanManagement.API.Services
{
    public interface ICustomerService
    {
        Task<List<Customer>>      GetCustomersAsync();
        Task<Customer?>           GetCustomerByIdAsync(int id);
        Task<CustomerResponseDto> AddCustomerAsync(CustomerCreateDto dto);
    }
}