using BankLoanManagement.API.DTOs;
using BankLoanManagement.API.Models;

namespace BankLoanManagement.API.Services
{
    public interface ILoanService
    {
        Task<List<LoanApplication>> GetAllLoansAsync();
        Task<LoanApplication?>      GetLoanByIdAsync(int id);
        Task<LoanApplication>       ApplyLoanAsync(LoanApplicationDto dto);
        Task<LoanApplication?>      ApproveLoanAsync(int id);
        Task<LoanApplication?>      RejectLoanAsync(int id);
        double                      CalculateEMI(decimal principal, decimal rate, int months);
    }
}