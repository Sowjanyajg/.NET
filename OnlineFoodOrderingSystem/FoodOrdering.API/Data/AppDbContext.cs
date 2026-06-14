using Microsoft.EntityFrameworkCore;
using FoodOrdering.API.Models;

namespace FoodOrdering.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category>    Categories   { get; set; }
        public DbSet<FoodItem>    FoodItems    { get; set; }
        public DbSet<Customer>    Customers    { get; set; }
        public DbSet<Order>       Orders       { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
    }
}