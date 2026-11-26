using _20263.Model;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace _20263.Context
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Category>(e =>
            {

                e.ToTable("Categories");
                e.Property(x => x.Id).ValueGeneratedOnAdd();
                e.Property(x => x.Name).HasMaxLength(60);
                e.Property(x => x.Description).HasMaxLength(250);
                e.Property(x => x.CreatedAtUtc).HasDefaultValueSql("CURRENT_TIMESTAMP");
                e.HasIndex(x => x.Name).IsUnique();
            });

            builder.Entity<RecipeComment>(e =>
            {
                e.ToTable("RecipeComments");
                e.Property(x => x.Text).HasMaxLength(1000).IsRequired();
                e.Property(x => x.CreatedAtUtc).HasDefaultValueSql("CURRENT_TIMESTAMP");

                e.HasOne(x => x.Recipe)
                    .WithMany(x => x.Comments)
                    .HasForeignKey(x => x.RecipeId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(x => x.User)
                    .WithMany()
                    .HasForeignKey(x => x.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasIndex(x => x.RecipeId);
                e.HasIndex(x => x.UserId);
            });
            builder.Entity<Ingredient>(e =>
            {
                e.ToTable("Ingredients");
                e.Property(x => x.Id).ValueGeneratedOnAdd();
                e.Property(x => x.Name).HasMaxLength(60);
                e.Property(x => x.Description).HasMaxLength(250);
                e.Property(x => x.CreatedAtUtc).HasDefaultValueSql("CURRENT_TIMESTAMP");
                e.HasIndex(x => x.Name).IsUnique();
            });
            builder.Entity<Recipe>(e =>
            {
                e.ToTable("Recipes");
                e.Property(x => x.Id).ValueGeneratedOnAdd();
                e.Property(x => x.Name).HasMaxLength(60);
                e.Property(x => x.Description).HasMaxLength(250);
                e.Property(x => x.CreatedAtUtc).HasDefaultValueSql("CURRENT_TIMESTAMP");
                e.HasIndex(x => x.Name).IsUnique();
            });

            builder.Entity<RecipeIngredient>(e =>
            {
                e.ToTable("RecipeIngredients");
                e.HasKey(x => new { x.RecipeId, x.IngredientId });
                e.Property(x => x.Unit).HasMaxLength(30).IsRequired();

                e.HasOne(x => x.Recipe)
                    .WithMany(x => x.RecipeIngredients)
                    .HasForeignKey(x => x.RecipeId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(x => x.Ingredient)
                    .WithMany()
                    .HasForeignKey(x => x.IngredientId)
                    .OnDelete(DeleteBehavior.Restrict);

            });

            builder.Entity<Recipe>()
                .HasMany(x => x.Categories)
                .WithMany(x => x.Recipes)
                .UsingEntity<Dictionary<string, object>>(
                    "RecipeCategories",
                    right => right.HasOne<Category>().WithMany().HasForeignKey("CategoryId"),
                    left => left.HasOne<Recipe>().WithMany().HasForeignKey("RecipeId"),
                    join =>
                    {
                        join.HasKey("RecipeId", "CategoryId");
                        join.ToTable("RecipeCategories");
                    });
        }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Ingredient> Ingredients { get; set; }
        public DbSet<Recipe> Recipes { get; set; }
        public DbSet<RecipeIngredient> RecipeIngredients { get; set; }
        public DbSet<RecipeComment> RecipeComments { get; set; }
    }
}