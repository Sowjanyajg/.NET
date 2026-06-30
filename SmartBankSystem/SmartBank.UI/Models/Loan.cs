namespace SmartBank.UI.Models
{
    public class Loan
    {
        public int     LoanId     { get; set; }
        public decimal Amount     { get; set; }
        public int     CustomerId { get; set; }
        public string  Status     { get; set; } = string.Empty;
    }
}