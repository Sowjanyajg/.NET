using FoodOrdering.API.DTOs;
using FoodOrdering.API.Models;
using FoodOrdering.API.Repositories;

namespace FoodOrdering.API.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository    _orderRepo;
        private readonly IFoodItemRepository _foodRepo;
        private readonly ICustomerRepository _customerRepo;

        public OrderService(
            IOrderRepository    orderRepo,
            IFoodItemRepository foodRepo,
            ICustomerRepository customerRepo)
        {
            _orderRepo    = orderRepo;
            _foodRepo     = foodRepo;
            _customerRepo = customerRepo;
        }

        public async Task<List<Order>> GetAllOrdersAsync()
            => await _orderRepo.GetAllAsync();

        public async Task<Order?> GetOrderByIdAsync(int id)
            => await _orderRepo.GetByIdAsync(id);

        public async Task<Order> CreateOrderAsync(OrderCreateDto dto)
        {
            // Validate customer
            var customer = await _customerRepo.GetByIdAsync(dto.CustomerId);
            if (customer == null)
                throw new Exception("Customer not found.");

            // Validate items and calculate total
            var orderDetails = new List<OrderDetail>();
            decimal totalAmount = 0;

            foreach (var item in dto.Items)
            {
                if (item.Quantity <= 0)
                    throw new Exception("Quantity must be greater than zero.");

                var food = await _foodRepo.GetByIdAsync(item.FoodId);
                if (food == null)
                    throw new Exception($"Food item {item.FoodId} not found.");

                if (!food.IsAvailable)
                    throw new Exception($"{food.FoodName} is not available.");

                decimal lineTotal = food.Price * item.Quantity;
                totalAmount += lineTotal;

                orderDetails.Add(new OrderDetail
                {
                    FoodId    = item.FoodId,
                    Quantity  = item.Quantity,
                    UnitPrice = food.Price
                });
            }

            var order = new Order
            {
                CustomerId   = dto.CustomerId,
                OrderDate    = DateTime.Now,
                TotalAmount  = totalAmount,
                Status       = "Pending",
                OrderDetails = orderDetails
            };

            return await _orderRepo.AddAsync(order);
        }

        public async Task<Order?> UpdateOrderStatusAsync(int id, string status)
            => await _orderRepo.UpdateStatusAsync(id, status);

        public async Task<Order?> CancelOrderAsync(int id)
        {
            var order = await _orderRepo.GetByIdAsync(id);
            if (order == null)
                throw new Exception("Order not found.");

            if (order.Status == "Delivered")
                throw new Exception("Delivered orders cannot be cancelled.");

            return await _orderRepo.UpdateStatusAsync(id, "Cancelled");
        }
    }
}