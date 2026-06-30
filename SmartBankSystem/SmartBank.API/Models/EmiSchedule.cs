namespace SmartBank.API.Models
{
    public class EmiSchedule
    {
        public decimal Principal { get; set; }
        public decimal Rate      { get; set; }
        public int     Tenure    { get; set; }
        public decimal Emi       { get; set; }
    }
}