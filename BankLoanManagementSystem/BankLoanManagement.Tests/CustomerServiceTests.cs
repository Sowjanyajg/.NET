using BankLoanManagement.API.DTOs;
using BankLoanManagement.API.Models;
using BankLoanManagement.API.Repositories;
using BankLoanManagement.API.Services;
using Moq;

namespace BankLoanManagement.Tests
{
    public class CustomerServiceTests
    {
        private readonly Mock<ICustomerRepository> _mockRepo;
        private readonly CustomerService           _service;

        public CustomerServiceTests()
        {
            _mockRepo = new Mock<ICustomerRepository>();
            _service  = new CustomerService(_mockRepo.Object);
        }

        // Test 1 — Get all customers
        [Fact]
        public async Task GetCustomersAsync_ReturnsAllCustomers()
        {
            // Arrange
            var fakeCustomers = new List<Customer>
            {
                new Customer { CustomerId = 1, FullName = "Ravi Kumar",  Email = "ravi@gmail.com",  AnnualIncome = 600000 },
                new Customer { CustomerId = 2, FullName = "Priya Singh", Email = "priya@gmail.com", AnnualIncome = 450000 }
            };
            _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(fakeCustomers);

            // Act
            var result = await _service.GetCustomersAsync();

            // Assert
            Assert.Equal(2, result.Count);
            Assert.Equal("Ravi Kumar", result[0].FullName);
        }

        // Test 2 — Get customer by ID
        [Fact]
        public async Task GetCustomerByIdAsync_ReturnsCorrectCustomer()
        {
            // Arrange
            var fakeCustomer = new Customer
            {
                CustomerId   = 1,
                FullName     = "Ravi Kumar",
                Email        = "ravi@gmail.com",
                AnnualIncome = 600000
            };
            _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(fakeCustomer);

            // Act
            var result = await _service.GetCustomerByIdAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Ravi Kumar", result.FullName);
        }

        // Test 3 — Get customer returns null when not found
        [Fact]
        public async Task GetCustomerByIdAsync_ReturnsNull_WhenNotFound()
        {
            // Arrange
            _mockRepo.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Customer?)null);

            // Act
            var result = await _service.GetCustomerByIdAsync(99);

            // Assert
            Assert.Null(result);
        }

        // Test 4 — Add customer returns response DTO
        [Fact]
        public async Task AddCustomerAsync_ReturnsCustomerResponseDto()
        {
            // Arrange
            var dto = new CustomerCreateDto
            {
                FullName     = "Ravi Kumar",
                Email        = "ravi@gmail.com",
                MobileNumber = "9999999999",
                AnnualIncome = 600000
            };

            var savedCustomer = new Customer
            {
                CustomerId   = 1,
                FullName     = dto.FullName,
                Email        = dto.Email,
                MobileNumber = dto.MobileNumber,
                AnnualIncome = dto.AnnualIncome
            };

            _mockRepo.Setup(r => r.AddAsync(It.IsAny<Customer>()))
                     .ReturnsAsync(savedCustomer);

            // Act
            var result = await _service.AddCustomerAsync(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Ravi Kumar", result.FullName);
            Assert.Equal(1,            result.CustomerId);
        }
    }
}