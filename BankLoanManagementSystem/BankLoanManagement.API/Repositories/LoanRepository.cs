using BankLoanManagement.API.Data;
using BankLoanManagement.API.Models;
using Microsoft.EntityFrameworkCore;

namespace BankLoanManagement.API.Repositories
{
    public class LoanRepository : ILoanRepository
    {
        private readonly AppDbContext _context;

        public LoanRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<LoanApplication>> GetAllAsync()
        {
            return await _context.LoanApplications
                .Include(l => l.Customer)
                .Include(l => l.LoanType)
                .ToListAsync();
        }

        public async Task<LoanApplication?> GetByIdAsync(int id)
        {
            return await _context.LoanApplications
                .Include(l => l.Customer)
                .Include(l => l.LoanType)
                .FirstOrDefaultAsync(l => l.ApplicationId == id);
        }

        public async Task<LoanApplication> AddAsync(LoanApplication loan)
        {
            await _context.LoanApplications.AddAsync(loan);
            await _context.SaveChangesAsync();
            return loan;
        }

        public async Task<LoanApplication?> UpdateStatusAsync(int id, string status)
        {
            var loan = await _context.LoanApplications.FindAsync(id);
            if (loan == null) return null;

            loan.Status = status;
            await _context.SaveChangesAsync();
            return loan;
        }
    }
}
