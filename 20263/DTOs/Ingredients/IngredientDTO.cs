using System.ComponentModel.DataAnnotations;

namespace _20263.DTOs.Ingredients
{
    public class IngredientDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string? Description { get; set; }
        public DateTime CreatedAtUtc { get; set; }
    }
    public class IngredientCreateDto
    {
        [Required]
        [StringLength(60, MinimumLength = 2)]
        public string Name { get; set; } = default!;
        [StringLength(250)]
        public string? Description { get; set; }
    }
    public class IngredientUpdateDto
    {
        [Required]
        [StringLength(60, MinimumLength = 2)]
        public string Name { get; set; } = default!;
        [StringLength(250)]
        public string? Description { get; set; }
    }
    public class IngredientQuantityDTO
    {
        public int IngredientId { get; set; }
        public string IngredientName { get; set; } = default!;
        public double Quantity { get; set; }
        public string Unit { get; set; } = default!;
    }
}
