using FoodOrdering.API.DTOs;
using FoodOrdering.API.Models;
using FoodOrdering.API.Repositories;
using FoodOrdering.API.Services;
using Moq;

namespace FoodOrdering.Tests
{
    public class FoodItemServiceTests
    {
        private readonly Mock<IFoodItemRepository> _mockRepo;
        private readonly FoodItemService           _service;

        public FoodItemServiceTests()
        {
            _mockRepo = new Mock<IFoodItemRepository>();
            _service  = new FoodItemService(_mockRepo.Object);
        }

        // Test 1 — Add food item successfully
        [Fact]
        public async Task AddFoodItemAsync_ReturnsCreatedItem()
        {
            // Arrange
            var dto = new FoodItemCreateDto
            {
                FoodName    = "Paneer Tikka",
                Price       = 180,
                CategoryId  = 1,
                IsAvailable = true
            };

            var savedItem = new FoodItem
            {
                FoodId      = 1,
                FoodName    = dto.FoodName,
                Price       = dto.Price,
                CategoryId  = dto.CategoryId,
                IsAvailable = dto.IsAvailable
            };

            _mockRepo.Setup(r => r.AddAsync(It.IsAny<FoodItem>()))
                     .ReturnsAsync(savedItem);

            // Act
            var result = await _service.AddFoodItemAsync(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Paneer Tikka", result.FoodName);
            Assert.Equal(180,            result.Price);
        }

        // Test 2 — Update food item successfully
        [Fact]
        public async Task UpdateFoodItemAsync_ReturnsUpdatedItem()
        {
            // Arrange
            var dto = new FoodItemCreateDto
            {
                FoodName    = "Paneer Tikka Special",
                Price       = 220,
                CategoryId  = 1,
                IsAvailable = true
            };

            var updatedItem = new FoodItem
            {
                FoodId   = 1,
                FoodName = dto.FoodName,
                Price    = dto.Price
            };

            _mockRepo.Setup(r => r.UpdateAsync(1, It.IsAny<FoodItem>()))
                     .ReturnsAsync(updatedItem);

            // Act
            var result = await _service.UpdateFoodItemAsync(1, dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Paneer Tikka Special", result.FoodName);
            Assert.Equal(220,                    result.Price);
        }

        // Test 3 — Delete food item successfully
        [Fact]
        public async Task DeleteFoodItemAsync_ReturnsTrue_WhenExists()
        {
            // Arrange
            _mockRepo.Setup(r => r.DeleteAsync(1)).ReturnsAsync(true);

            // Act
            var result = await _service.DeleteFoodItemAsync(1);

            // Assert
            Assert.True(result);
        }

        // Test 4 — Delete food item returns false when not found
        [Fact]
        public async Task DeleteFoodItemAsync_ReturnsFalse_WhenNotFound()
        {
            // Arrange
            _mockRepo.Setup(r => r.DeleteAsync(99)).ReturnsAsync(false);

            // Act
            var result = await _service.DeleteFoodItemAsync(99);

            // Assert
            Assert.False(result);
        }

        // Test 5 — Get all food items
        [Fact]
        public async Task GetAllFoodItemsAsync_ReturnsAllItems()
        {
            // Arrange
            var fakeItems = new List<FoodItem>
            {
                new FoodItem { FoodId = 1, FoodName = "Pizza",  Price = 250, IsAvailable = true  },
                new FoodItem { FoodId = 2, FoodName = "Burger", Price = 150, IsAvailable = false }
            };
            _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(fakeItems);

            // Act
            var result = await _service.GetAllFoodItemsAsync();

            // Assert
            Assert.Equal(2, result.Count);
        }
    }
}