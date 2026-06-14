using System.ComponentModel.DataAnnotations;

namespace BankLoanManagement.API.Models
{
    public class LoanType
    {
        [Key]
        public int     LoanTypeId       { get; set; }

        [Required]
        public string  LoanName         { get; set; } = string.Empty;

        public decimal InterestRate     { get; set; }
        public decimal MaxLoanAmount    { get; set; }
        public int     MaxTenureMonths  { get; set; }

        public List<LoanApplication> LoanApplications { get; set; } = new();
    }
}