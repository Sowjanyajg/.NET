using System.ComponentModel.DataAnnotations;

namespace FoodOrdering.API.Models
{
    public class Category
    {
        [Key]
        public int    CategoryId   { get; set; }

        [Required]
        public string CategoryName { get; set; } = string.Empty;

        public string Description  { get; set; } = string.Empty;

        // Navigation
        public List<FoodItem> FoodItems { get; set; } = new();
    }
}