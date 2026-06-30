using SmartBank.API.Models;

namespace SmartBank.API.Repositories
{
    public interface ILoanRepository
    {
        Task<List<Loan>> GetAllAsync();
        Task<Loan?>      GetByIdAsync(int id);
        Task<Loan>       AddAsync(Loan loan);
    }
}