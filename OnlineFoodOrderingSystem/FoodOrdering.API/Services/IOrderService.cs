using FoodOrdering.API.DTOs;
using FoodOrdering.API.Models;

namespace FoodOrdering.API.Services
{
    public interface IOrderService
    {
        Task<List<Order>>        GetAllOrdersAsync();
        Task<Order?>             GetOrderByIdAsync(int id);
        Task<Order>              CreateOrderAsync(OrderCreateDto dto);
        Task<Order?>             UpdateOrderStatusAsync(int id, string status);
        Task<Order?>             CancelOrderAsync(int id);
    }
}