using BankLoanManagement.API.Models;

namespace BankLoanManagement.API.Repositories
{
    public interface ILoanRepository
    {
        Task<List<LoanApplication>> GetAllAsync();
        Task<LoanApplication?>      GetByIdAsync(int id);
        Task<LoanApplication>       AddAsync(LoanApplication loan);
        Task<LoanApplication?>      UpdateStatusAsync(int id, string status);
    }
}