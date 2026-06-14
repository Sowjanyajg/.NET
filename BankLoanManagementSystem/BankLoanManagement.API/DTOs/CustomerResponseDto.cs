namespace BankLoanManagement.API.DTOs
{
    public class CustomerResponseDto
    {
        public int     CustomerId   { get; set; }
        public string  FullName     { get; set; } = string.Empty;
        public string  Email        { get; set; } = string.Empty;
        public decimal AnnualIncome { get; set; }
    }
}