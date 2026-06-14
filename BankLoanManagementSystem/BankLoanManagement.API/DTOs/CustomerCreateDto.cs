using System.ComponentModel.DataAnnotations;

namespace BankLoanManagement.API.DTOs
{
    public class CustomerCreateDto
    {
        [Required]
        public string  FullName     { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string  Email        { get; set; } = string.Empty;

        [Required]
        public string  MobileNumber { get; set; } = string.Empty;

        public string  Address      { get; set; } = string.Empty;
        public string  PANNumber    { get; set; } = string.Empty;

        [Required]
        public decimal AnnualIncome { get; set; }
    }
}