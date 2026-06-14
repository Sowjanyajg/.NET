using System.ComponentModel.DataAnnotations;

namespace FoodOrdering.API.DTOs
{
    public class OrderCreateDto
    {
        [Required]
        public int                    CustomerId { get; set; }

        [Required]
        public List<OrderItemDto>     Items      { get; set; } = new();
    }

    public class OrderItemDto
    {
        [Required]
        public int FoodId   { get; set; }

        [Required]
        public int Quantity  { get; set; }
    }
}