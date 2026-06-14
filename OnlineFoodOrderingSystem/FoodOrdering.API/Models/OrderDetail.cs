using System.ComponentModel.DataAnnotations;

namespace FoodOrdering.API.Models
{
    public class OrderDetail
    {
        [Key]
        public int     OrderDetailId { get; set; }

        [Required]
        public int     OrderId       { get; set; }

        [Required]
        public int     FoodId        { get; set; }

        [Required]
        public int     Quantity      { get; set; }

        public decimal UnitPrice     { get; set; }

        // Navigation
        public Order?    Order    { get; set; }
        public FoodItem? FoodItem { get; set; }
    }
}