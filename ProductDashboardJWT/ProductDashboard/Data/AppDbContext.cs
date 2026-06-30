using Microsoft.EntityFrameworkCore;
using ProductDashboard.Models;

namespace ProductDashboard.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User>    Users    { get; set; }
        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed an Admin user (password: Admin@123)
            modelBuilder.Entity<User>().HasData(new User
            {
                UserId       = 1,
                Email        = "admin@dashboard.com",
                PasswordHash = "$2a$11$8K1p/a0dURXAm7QiTRqJ2.GS7gAfhPVZRoX5JjzGZJrJVQzVxlz5e", // Admin@123
                Role         = "Admin"
            });
        }
    }
}