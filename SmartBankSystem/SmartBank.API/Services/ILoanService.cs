using SmartBank.API.Models;

namespace SmartBank.API.Services
{
    public interface ILoanService
    {
        Task<List<Loan>> GetAllLoansAsync();
        Task<Loan?>      GetLoanByIdAsync(int id);
        Task<Loan>       ApplyLoanAsync(Loan loan);
        double           CalculateEMI(decimal principal, decimal rate, int months);
    }
}