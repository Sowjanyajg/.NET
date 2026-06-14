using FoodOrdering.API.DTOs;
using FoodOrdering.API.Models;
using FoodOrdering.API.Repositories;
using FoodOrdering.API.Services;
using Moq;

namespace FoodOrdering.Tests
{
    public class OrderServiceTests
    {
        private readonly Mock<IOrderRepository>    _mockOrderRepo;
        private readonly Mock<IFoodItemRepository> _mockFoodRepo;
        private readonly Mock<ICustomerRepository> _mockCustomerRepo;
        private readonly OrderService              _service;

        public OrderServiceTests()
        {
            _mockOrderRepo    = new Mock<IOrderRepository>();
            _mockFoodRepo     = new Mock<IFoodItemRepository>();
            _mockCustomerRepo = new Mock<ICustomerRepository>();
            _service          = new OrderService(
                                    _mockOrderRepo.Object,
                                    _mockFoodRepo.Object,
                                    _mockCustomerRepo.Object);
        }

        // Test 1 — Create order successfully
        [Fact]
        public async Task CreateOrderAsync_ReturnsOrder_WhenValid()
        {
            // Arrange
            var customer = new Customer
            {
                CustomerId = 1,
                FullName   = "Ravi Kumar"
            };

            var foodItem = new FoodItem
            {
                FoodId      = 1,
                FoodName    = "Pizza",
                Price       = 250,
                IsAvailable = true
            };

            var dto = new OrderCreateDto
            {
                CustomerId = 1,
                Items      = new List<OrderItemDto>
                {
                    new OrderItemDto { FoodId = 1, Quantity = 2 }
                }
            };

            var savedOrder = new Order
            {
                OrderId     = 1,
                CustomerId  = 1,
                TotalAmount = 500,
                Status      = "Pending"
            };

            _mockCustomerRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(customer);
            _mockFoodRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(foodItem);
            _mockOrderRepo.Setup(r => r.AddAsync(It.IsAny<Order>())).ReturnsAsync(savedOrder);

            // Act
            var result = await _service.CreateOrderAsync(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Pending", result.Status);
            Assert.Equal(500,       result.TotalAmount);
        }

        // Test 2 — Fail when food item unavailable
        [Fact]
        public async Task CreateOrderAsync_ThrowsException_WhenFoodUnavailable()
        {
            // Arrange
            var customer = new Customer { CustomerId = 1 };
            var foodItem = new FoodItem
            {
                FoodId      = 1,
                FoodName    = "Pizza",
                Price       = 250,
                IsAvailable = false  // unavailable
            };

            var dto = new OrderCreateDto
            {
                CustomerId = 1,
                Items      = new List<OrderItemDto>
                {
                    new OrderItemDto { FoodId = 1, Quantity = 1 }
                }
            };

            _mockCustomerRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(customer);
            _mockFoodRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(foodItem);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<Exception>(
                () => _service.CreateOrderAsync(dto));
            Assert.Contains("not available", ex.Message.ToLower());
        }

        // Test 3 — Fail when quantity is zero
        [Fact]
        public async Task CreateOrderAsync_ThrowsException_WhenQuantityZero()
        {
            // Arrange
            var customer = new Customer { CustomerId = 1 };

            var dto = new OrderCreateDto
            {
                CustomerId = 1,
                Items      = new List<OrderItemDto>
                {
                    new OrderItemDto { FoodId = 1, Quantity = 0 } // invalid
                }
            };

            _mockCustomerRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(customer);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<Exception>(
                () => _service.CreateOrderAsync(dto));
            Assert.Contains("quantity", ex.Message.ToLower());
        }

        // Test 4 — Cancel order successfully
        [Fact]
        public async Task CancelOrderAsync_ReturnsCancelledOrder()
        {
            // Arrange
            var order = new Order
            {
                OrderId = 1,
                Status  = "Pending"
            };

            var cancelledOrder = new Order
            {
                OrderId = 1,
                Status  = "Cancelled"
            };

            _mockOrderRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(order);
            _mockOrderRepo.Setup(r => r.UpdateStatusAsync(1, "Cancelled"))
                          .ReturnsAsync(cancelledOrder);

            // Act
            var result = await _service.CancelOrderAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Cancelled", result.Status);
        }

        // Test 5 — Cannot cancel delivered order
        [Fact]
        public async Task CancelOrderAsync_ThrowsException_WhenDelivered()
        {
            // Arrange
            var order = new Order
            {
                OrderId = 1,
                Status  = "Delivered"
            };

            _mockOrderRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(order);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<Exception>(
                () => _service.CancelOrderAsync(1));
            Assert.Contains("cannot be cancelled", ex.Message.ToLower());
        }

        // Test 6 — Calculate total amount correctly
        [Fact]
        public async Task CreateOrderAsync_CalculatesTotalCorrectly()
        {
            // Arrange
            var customer = new Customer { CustomerId = 1 };

            var food1 = new FoodItem { FoodId = 1, FoodName = "Pizza",  Price = 250, IsAvailable = true };
            var food2 = new FoodItem { FoodId = 2, FoodName = "Burger", Price = 150, IsAvailable = true };

            var dto = new OrderCreateDto
            {
                CustomerId = 1,
                Items      = new List<OrderItemDto>
                {
                    new OrderItemDto { FoodId = 1, Quantity = 2 }, // 500
                    new OrderItemDto { FoodId = 2, Quantity = 3 }  // 450
                }
            };

            var savedOrder = new Order
            {
                OrderId     = 1,
                TotalAmount = 950, // 500 + 450
                Status      = "Pending"
            };

            _mockCustomerRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(customer);
            _mockFoodRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(food1);
            _mockFoodRepo.Setup(r => r.GetByIdAsync(2)).ReturnsAsync(food2);
            _mockOrderRepo.Setup(r => r.AddAsync(It.IsAny<Order>())).ReturnsAsync(savedOrder);

            // Act
            var result = await _service.CreateOrderAsync(dto);

            // Assert
            Assert.Equal(950, result.TotalAmount);
        }
    }
}