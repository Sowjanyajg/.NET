using BankLoanManagement.API.DTOs;
using BankLoanManagement.API.Models;
using BankLoanManagement.API.Repositories;


namespace BankLoanManagement.API.Services
{
    public class LoanService : ILoanService
    {
        private readonly ILoanRepository     _loanRepo;
        private readonly ICustomerRepository _customerRepo;

        public LoanService(ILoanRepository loanRepo, ICustomerRepository customerRepo)
        {
            _loanRepo     = loanRepo;
            _customerRepo = customerRepo;
        }

        public async Task<List<LoanApplication>> GetAllLoansAsync()
        {
            return await _loanRepo.GetAllAsync();
        }

        public async Task<LoanApplication?> GetLoanByIdAsync(int id)
        {
            return await _loanRepo.GetByIdAsync(id);
        }

        public async Task<LoanApplication> ApplyLoanAsync(LoanApplicationDto dto)
        {
            // Business validation
            var customer = await _customerRepo.GetByIdAsync(dto.CustomerId);
            if (customer == null)
                throw new Exception("Customer not found.");

            if (customer.AnnualIncome < 300000)
                throw new Exception("Customer income must be greater than 300,000.");

            var loan = new LoanApplication
            {
                CustomerId      = dto.CustomerId,
                LoanTypeId      = dto.LoanTypeId,
                RequestedAmount = dto.RequestedAmount,
                TenureMonths    = dto.TenureMonths,
                Purpose         = dto.Purpose,
                Status          = "Pending"
            };

            return await _loanRepo.AddAsync(loan);
        }

        public async Task<LoanApplication?> ApproveLoanAsync(int id)
        {
            return await _loanRepo.UpdateStatusAsync(id, "Approved");
        }

        public async Task<LoanApplication?> RejectLoanAsync(int id)
        {
            return await _loanRepo.UpdateStatusAsync(id, "Rejected");
        }

        // Phase 19 — EMI Calculation
        public double CalculateEMI(decimal principal, decimal rate, int months)
        {
            double P = (double)principal;
            double r = (double)(rate / 100) / 12; // monthly rate
            int    n = months;

            double emi = (P * r * Math.Pow(1 + r, n))
                       / (Math.Pow(1 + r, n) - 1);

            return Math.Round(emi, 2);
        }
    }
}