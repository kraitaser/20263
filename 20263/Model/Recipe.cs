namespace _20263.Model
{
    public class Recipe
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string? Description { get; set; }
        public DateTime CreatedAtUtc { get; set; }

        public ICollection<RecipeIngredient> RecipeIngredients { get; set; } = new List<RecipeIngredient>();
        public ICollection<Category> Categories { get; set; } = new List<Category>();
        public ICollection<RecipeComment> Comments { get; set; } = new List<RecipeComment>();
    }
}
    