namespace _20263.Model
{
    public class RecipeComment
    {
        public int Id { get; set; }
        public int RecipeId { get; set; }
        public Recipe Recipe { get; set; } = default!;
        public string UserId { get; set; } = default!;
        public ApplicationUser User { get; set; } = default!;
        public string Text { get; set; } = default!;
        public DateTime CreatedAtUtc { get; set; }
    }
}
