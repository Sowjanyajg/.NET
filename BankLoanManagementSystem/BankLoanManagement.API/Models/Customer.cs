using System.ComponentModel.DataAnnotations;

namespace BankLoanManagement.API.Models
{
    public class Customer
    {
        [Key]
        public int     CustomerId    { get; set; }

        [Required]
        public string  FullName      { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string  Email         { get; set; } = string.Empty;

        [Required]
        public string  MobileNumber  { get; set; } = string.Empty;

        public string  Address       { get; set; } = string.Empty;
        public string  PANNumber     { get; set; } = string.Empty;

        [Required]
        public decimal AnnualIncome  { get; set; }

        public List<LoanApplication> LoanApplications { get; set; } = new();
    }
}