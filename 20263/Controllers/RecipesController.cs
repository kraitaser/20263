namespace _20263.Controllers;

using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Security.Claims;
using _20263.Context;
using _20263.DTOs.Ingredients;
using _20263.DTOs.Recipes;
using _20263.Model;

[ApiController]
[Route("api/[controller]")]
public class RecipesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public RecipesController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<RecipeDTO>>> Get()
    {
        var recipes = await _context.Recipes
            .Include(x => x.Categories)
            .Include(x => x.RecipeIngredients)
                .ThenInclude(x => x.Ingredient)
            .Include(x => x.Comments)
                .ThenInclude(x => x.User)
            .ToListAsync();

        return recipes.Select(ToDto).ToList();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RecipeDTO>> Get(int id)
    {
        var recipe = await Query().FirstOrDefaultAsync(x => x.Id == id);
        return recipe is null ? NotFound() : ToDto(recipe);
    }

    [HttpGet("{name:alpha}")]
    public async Task<ActionResult<RecipeDTO>> Get(string name)
    {
        var recipe = await Query().FirstOrDefaultAsync(x => x.Name == name);
        return recipe is null ? NotFound() : ToDto(recipe);
    }

    [HttpPost]
    public async Task<ActionResult<RecipeDTO>> Create(RecipeCreateDto dto)
    {
        var validation = await LoadRelations(dto.Ingredients, dto.CategoryIds);
        if (validation.Error is not null)
            return BadRequest(validation.Error);

        var recipe = new Recipe
        {
            Name = dto.Name,
            Description = dto.Description,
            Categories = validation.Categories!
        };

        recipe.RecipeIngredients = dto.Ingredients.Select(x => new RecipeIngredient
        {
            IngredientId = x.IngredientId,
            Quantity = x.Quantity,
            Unit = x.Unit
        }).ToList();

        _context.Recipes.Add(recipe);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = recipe.Id }, ToDto(await Query().FirstAsync(x => x.Id == recipe.Id)));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, RecipeUpdateDto dto)
    {
        var recipe = await Query().FirstOrDefaultAsync(x => x.Id == id);
        if (recipe is null)
            return NotFound();

        var validation = await LoadRelations(dto.Ingredients, dto.CategoryIds);
        if (validation.Error is not null)
            return BadRequest(validation.Error);

        recipe.Name = dto.Name;
        recipe.Description = dto.Description;
        recipe.Categories = validation.Categories!;
        recipe.RecipeIngredients.Clear();
        foreach (var item in dto.Ingredients)
        {
            recipe.RecipeIngredients.Add(new RecipeIngredient
            {
                RecipeId = recipe.Id,
                IngredientId = item.IngredientId,
                Quantity = item.Quantity,
                Unit = item.Unit
            });
        }

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var recipe = await _context.Recipes.FirstOrDefaultAsync(x => x.Id == id);
        if (recipe is null)
            return NotFound();

        _context.Recipes.Remove(recipe);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    private IQueryable<Recipe> Query() => _context.Recipes
        .Include(x => x.Categories)
        .Include(x => x.RecipeIngredients)
                .ThenInclude(x => x.Ingredient)
            .Include(x => x.Comments)
                .ThenInclude(x => x.User);

    private async Task<(List<Category>? Categories, string? Error)> LoadRelations(
        List<RecipeIngredientInputDto> ingredients,
        List<int> categoryIds)
    {
        var ingredientIds = ingredients.Select(x => x.IngredientId).ToList();
        if (ingredientIds.Count != ingredientIds.Distinct().Count())
            return (null, "No se puede repetir un ingrediente en la misma receta.");

        var existingIngredientIds = await _context.Ingredients
            .Where(x => ingredientIds.Contains(x.Id))
            .Select(x => x.Id)
            .ToListAsync();
        var missingIngredients = ingredientIds.Except(existingIngredientIds).ToList();
        if (missingIngredients.Count > 0)
            return (null, $"Los ingredientes no existen: {string.Join(", ", missingIngredients)}.");

        var distinctCategoryIds = categoryIds.Distinct().ToList();
        var categories = await _context.Categories
            .Where(x => distinctCategoryIds.Contains(x.Id))
            .ToListAsync();
        var missingCategories = distinctCategoryIds.Except(categories.Select(x => x.Id)).ToList();
        if (missingCategories.Count > 0)
            return (null, $"Las categorías no existen: {string.Join(", ", missingCategories)}.");

        return (categories, null);
    }

    [HttpGet("{recipeId:int}/comments")]
    public async Task<ActionResult<List<RecipeCommentDTO>>> GetComments(int recipeId)
    {
        var recipeExists = await _context.Recipes.AnyAsync(x => x.Id == recipeId);
        if (!recipeExists)
            return NotFound();

        var comments = await _context.RecipeComments
            .Where(x => x.RecipeId == recipeId)
            .Include(x => x.User)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync();

        return comments.Select(ToCommentDto).ToList();
    }

    [HttpPost("{recipeId:int}/comments")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<ActionResult<RecipeCommentDTO>> AddComment(
        int recipeId,
        RecipeCommentCreateDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var recipeExists = await _context.Recipes.AnyAsync(x => x.Id == recipeId);
        if (!recipeExists)
            return NotFound();

        var userExists = await _context.Users.AnyAsync(x => x.Id == userId);
        if (!userExists)
            return Unauthorized();

        var comment = new RecipeComment
        {
            RecipeId = recipeId,
            UserId = userId,
            Text = dto.Text.Trim()
        };

        _context.RecipeComments.Add(comment);
        await _context.SaveChangesAsync();

        await _context.Entry(comment).Reference(x => x.User).LoadAsync();
        return CreatedAtAction(nameof(GetComments), new { recipeId }, ToCommentDto(comment));
    }

    private static RecipeDTO ToDto(Recipe recipe) => new()
    {
        Id = recipe.Id,
        Name = recipe.Name,
        Description = recipe.Description,
        CreatedAtUtc = recipe.CreatedAtUtc,
        CategoryIds = recipe.Categories.Select(x => x.Id).ToList(),
        Ingredients = recipe.RecipeIngredients.Select(x => new IngredientQuantityDTO
        {
            IngredientId = x.IngredientId,
            IngredientName = x.Ingredient.Name,
            Quantity = x.Quantity,
            Unit = x.Unit
        }).ToList(),
        Comments = recipe.Comments.Select(ToCommentDto).ToList()
    };

    private static RecipeCommentDTO ToCommentDto(RecipeComment comment) => new()
    {
        Id = comment.Id,
        Text = comment.Text,
        CreatedAtUtc = comment.CreatedAtUtc,
        UserId = comment.UserId,
        UserName = comment.User.UserName ?? comment.User.Email ?? comment.UserId,
        DisplayName = comment.User.DisplayName
    };
}