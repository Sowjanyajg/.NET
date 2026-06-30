using System.ComponentModel.DataAnnotations;

namespace SmartBank.API.Models
{
    public class Loan
    {
        [Key]
        public int     LoanId     { get; set; }

        [Required]
        public decimal Amount     { get; set; }

        [Required]
        public int     CustomerId { get; set; }

        public string  Status     { get; set; } = "Pending";

        // Navigation
        public Customer? Customer { get; set; }
    }
}