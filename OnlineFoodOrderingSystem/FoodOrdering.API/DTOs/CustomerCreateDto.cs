using System.ComponentModel.DataAnnotations;

namespace FoodOrdering.API.DTOs
{
    public class CustomerCreateDto
    {
        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email    { get; set; } = string.Empty;

        [Required]
        public string Phone    { get; set; } = string.Empty;

        public string Address  { get; set; } = string.Empty;
    }
}