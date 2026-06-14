using System.ComponentModel.DataAnnotations;

namespace FoodOrdering.API.Models
{
    public class Order
    {
        [Key]
        public int      OrderId     { get; set; }

        [Required]
        public int      CustomerId  { get; set; }

        public DateTime OrderDate   { get; set; } = DateTime.Now;

        public decimal  TotalAmount { get; set; }

        public string   Status      { get; set; } = "Pending";

        // Navigation
        public Customer?         Customer     { get; set; }
        public List<OrderDetail> OrderDetails { get; set; } = new();
    }
}