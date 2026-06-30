using System.ComponentModel.DataAnnotations;

namespace SmartBank.API.Models
{
    public class Customer
    {
        [Key]
        public int    CustomerId { get; set; }

        [Required]
        public string Name       { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email      { get; set; } = string.Empty;

        [Required]
        public string Phone      { get; set; } = string.Empty;

        // Navigation
        public List<Loan> Loans { get; set; } = new();
    }
}