using System.ComponentModel.DataAnnotations;

namespace FoodOrdering.API.Models
{
    public class Customer
    {
        [Key]
        public int    CustomerId { get; set; }

        [Required]
        public string FullName   { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email      { get; set; } = string.Empty;

        [Required]
        public string Phone      { get; set; } = string.Empty;

        public string Address    { get; set; } = string.Empty;

        // Navigation
        public List<Order> Orders { get; set; } = new();
    }
}