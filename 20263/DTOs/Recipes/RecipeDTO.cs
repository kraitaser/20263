using System.ComponentModel.DataAnnotations;
using _20263.DTOs.Ingredients;

namespace _20263.DTOs.Recipes
{
    public class RecipeDTO
    {  
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string? Description { get; set; }
        public DateTime CreatedAtUtc { get; set; }
        public List<IngredientQuantityDTO> Ingredients { get; set; } = new();
        public List<int> CategoryIds { get; set; } = new();
    }
    public class RecipeCreateDto
    {
        [Required]
        [StringLength(60, MinimumLength = 2)]
        public string Name { get; set; } = default!;
        [StringLength(250)]
        public string? Description { get; set; }
        public List<RecipeIngredientInputDto> Ingredients { get; set; } = new();
        public List<int> CategoryIds { get; set; } = new();
    }
    public class RecipeUpdateDto : RecipeCreateDto
    {
    }

    public class RecipeIngredientInputDto
    {
        [Range(1, int.MaxValue)]
        public int IngredientId { get; set; }

        [Range(0.01, double.MaxValue)]
        public double Quantity { get; set; }

        [Required]
        [StringLength(30)]
        public string Unit { get; set; } = default!;
    }

}
