using System.ComponentModel.DataAnnotations;

namespace BankLoanManagement.API.Models
{
    public class LoanApplication
    {
        [Key]
        public int     ApplicationId    { get; set; }

        [Required]
        public int     CustomerId       { get; set; }

        [Required]
        public int     LoanTypeId       { get; set; }

        [Required]
        public decimal RequestedAmount  { get; set; }

        [Required]
        public int     TenureMonths     { get; set; }

        public string  Purpose          { get; set; } = string.Empty;
        public string  Status           { get; set; } = "Pending";

        // Navigation
        public Customer?  Customer  { get; set; }
        public LoanType?  LoanType  { get; set; }
    }
}