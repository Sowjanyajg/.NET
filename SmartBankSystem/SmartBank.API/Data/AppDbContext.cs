using Microsoft.EntityFrameworkCore;
using SmartBank.API.Models;

namespace SmartBank.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Loan>     Loans     { get; set; }
    }
}