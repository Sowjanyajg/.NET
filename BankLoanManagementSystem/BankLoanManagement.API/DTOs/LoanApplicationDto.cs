using System.ComponentModel.DataAnnotations;

namespace BankLoanManagement.API.DTOs
{
    public class LoanApplicationDto
    {
        [Required]
        public int     CustomerId      { get; set; }

        [Required]
        public int     LoanTypeId      { get; set; }

        [Required]
        public decimal RequestedAmount { get; set; }

        [Required]
        public int     TenureMonths    { get; set; }

        public string  Purpose         { get; set; } = string.Empty;
    }
}