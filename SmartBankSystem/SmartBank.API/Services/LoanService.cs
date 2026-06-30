using SmartBank.API.Models;
using SmartBank.API.Repositories;

namespace SmartBank.API.Services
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

        public async Task<List<Loan>> GetAllLoansAsync()
            => await _loanRepo.GetAllAsync();

        public async Task<Loan?> GetLoanByIdAsync(int id)
            => await _loanRepo.GetByIdAsync(id);

        public async Task<Loan> ApplyLoanAsync(Loan loan)
        {
            var customer = await _customerRepo.GetByIdAsync(loan.CustomerId);
            if (customer == null)
                throw new Exception("Customer not found.");

            loan.Status = "Pending";
            return await _loanRepo.AddAsync(loan);
        }

        public double CalculateEMI(decimal principal, decimal rate, int months)
        {
            double P = (double)principal;
            double r = (double)(rate / 100) / 12;
            int    n = months;

            double emi = (P * r * Math.Pow(1 + r, n))
                       / (Math.Pow(1 + r, n) - 1);

            return Math.Round(emi, 2);
        }
    }
}