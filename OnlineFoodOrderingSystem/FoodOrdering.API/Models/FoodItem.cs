using System.ComponentModel.DataAnnotations;

namespace FoodOrdering.API.Models
{
    public class FoodItem
    {
        [Key]
        public int     FoodId      { get; set; }

        [Required]
        public string  FoodName    { get; set; } = string.Empty;

        [Required]
        public decimal Price       { get; set; }

        [Required]
        public int     CategoryId  { get; set; }

        public bool    IsAvailable { get; set; } = true;

        // Navigation
        public Category?          Category     { get; set; }
        public List<OrderDetail>  OrderDetails { get; set; } = new();
    }
}