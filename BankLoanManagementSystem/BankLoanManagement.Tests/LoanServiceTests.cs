using BankLoanManagement.API.DTOs;
using BankLoanManagement.API.Models;
using BankLoanManagement.API.Repositories;
using BankLoanManagement.API.Services;
using Moq;

namespace BankLoanManagement.Tests
{
    public class LoanServiceTests
    {
        private readonly Mock<ILoanRepository>     _mockLoanRepo;
        private readonly Mock<ICustomerRepository> _mockCustomerRepo;
        private readonly LoanService               _service;

        public LoanServiceTests()
        {
            _mockLoanRepo     = new Mock<ILoanRepository>();
            _mockCustomerRepo = new Mock<ICustomerRepository>();
            _service          = new LoanService(
                                    _mockLoanRepo.Object,
                                    _mockCustomerRepo.Object);
        }

        // Test 1 — Apply loan successfully
        [Fact]
        public async Task ApplyLoanAsync_ReturnsLoan_WhenValid()
        {
            // Arrange
            var customer = new Customer
            {
                CustomerId   = 1,
                FullName     = "Ravi Kumar",
                AnnualIncome = 600000
            };

            var dto = new LoanApplicationDto
            {
                CustomerId      = 1,
                LoanTypeId      = 1,
                RequestedAmount = 500000,
                TenureMonths    = 60,
                Purpose         = "Home renovation"
            };

            var savedLoan = new LoanApplication
            {
                ApplicationId   = 1,
                CustomerId      = 1,
                LoanTypeId      = 1,
                RequestedAmount = 500000,
                TenureMonths    = 60,
                Status          = "Pending"
            };

            _mockCustomerRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(customer);
            _mockLoanRepo.Setup(r => r.AddAsync(It.IsAny<LoanApplication>()))
                         .ReturnsAsync(savedLoan);

            // Act
            var result = await _service.ApplyLoanAsync(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Pending", result.Status);
            Assert.Equal(500000,    result.RequestedAmount);
        }

        // Test 2 — Apply loan fails when income is low
        [Fact]
        public async Task ApplyLoanAsync_ThrowsException_WhenIncomeLow()
        {
            // Arrange
            var customer = new Customer
            {
                CustomerId   = 1,
                AnnualIncome = 200000  // below 300000
            };

            var dto = new LoanApplicationDto
            {
                CustomerId      = 1,
                LoanTypeId      = 1,
                RequestedAmount = 500000,
                TenureMonths    = 60
            };

            _mockCustomerRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(customer);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<Exception>(
                () => _service.ApplyLoanAsync(dto));

            Assert.Contains("income", ex.Message.ToLower());
        }

        // Test 3 — Apply loan fails when customer not found
        [Fact]
        public async Task ApplyLoanAsync_ThrowsException_WhenCustomerNotFound()
        {
            // Arrange
            _mockCustomerRepo.Setup(r => r.GetByIdAsync(99))
                             .ReturnsAsync((Customer?)null);

            var dto = new LoanApplicationDto { CustomerId = 99 };

            // Act & Assert
            var ex = await Assert.ThrowsAsync<Exception>(
                () => _service.ApplyLoanAsync(dto));

            Assert.Contains("not found", ex.Message.ToLower());
        }

        // Test 4 — Approve loan
        [Fact]
        public async Task ApproveLoanAsync_ReturnsApprovedLoan()
        {
            // Arrange
            var loan = new LoanApplication
            {
                ApplicationId = 1,
                Status        = "Approved"
            };
            _mockLoanRepo.Setup(r => r.UpdateStatusAsync(1, "Approved"))
                         .ReturnsAsync(loan);

            // Act
            var result = await _service.ApproveLoanAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Approved", result.Status);
        }

        // Test 5 — Reject loan
        [Fact]
        public async Task RejectLoanAsync_ReturnsRejectedLoan()
        {
            // Arrange
            var loan = new LoanApplication
            {
                ApplicationId = 1,
                Status        = "Rejected"
            };
            _mockLoanRepo.Setup(r => r.UpdateStatusAsync(1, "Rejected"))
                         .ReturnsAsync(loan);

            // Act
            var result = await _service.RejectLoanAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Rejected", result.Status);
        }

       // Test 6 — EMI Calculation
[Fact]
public void CalculateEMI_ReturnsCorrectValue()
{
    // Arrange
    decimal principal = 500000;
    decimal rate      = 10;
    int     months    = 60;

    // Act
    double emi = _service.CalculateEMI(principal, rate, months);

    // Assert
    Assert.True(emi > 0);
    Assert.Equal(10623.52, emi);
}}}