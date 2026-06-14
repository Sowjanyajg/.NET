using FoodOrdering.API.DTOs;
using FoodOrdering.API.Models;

namespace FoodOrdering.API.Services
{
    public interface ICustomerService
    {
        Task<List<Customer>>      GetAllCustomersAsync();
        Task<Customer?>           GetCustomerByIdAsync(int id);
        Task<CustomerResponseDto> AddCustomerAsync(CustomerCreateDto dto);
        Task<Customer?>           UpdateCustomerAsync(int id, CustomerCreateDto dto);
        Task<bool>                DeleteCustomerAsync(int id);
    }
}