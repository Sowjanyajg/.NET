using System.ComponentModel.DataAnnotations;

namespace FoodOrdering.API.DTOs
{
    public class FoodItemCreateDto
    {
        [Required]
        public string  FoodName    { get; set; } = string.Empty;

        [Required]
        public decimal Price       { get; set; }

        [Required]
        public int     CategoryId  { get; set; }

        public bool    IsAvailable { get; set; } = true;
    }
}