namespace _20263.Controllers;

using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using _20263.Context;
using _20263.DTOs.Categories;
using _20263.Model;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public CategoriesController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<CategoryDTO>>> Get()
    {
        var categories = await _context.Categories.Include(x => x.Recipes).ToListAsync();
        return categories.Select(ToDto).ToList();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategoryDTO>> Get(int id)
    {
        var category = await Query().FirstOrDefaultAsync(x => x.Id == id);
        return category is null ? NotFound() : ToDto(category);
    }

    [HttpGet("{name:alpha}")]
    public async Task<ActionResult<CategoryDTO>> Get(string name)
    {
        var category = await Query().FirstOrDefaultAsync(x => x.Name == name);
        return category is null ? NotFound() : ToDto(category);
    }

    [HttpPost]
    public async Task<ActionResult<CategoryDTO>> Create(CategoryCreateDto dto)
    {
        var recipes = await GetRecipes(dto.RecipeIds);
        if (recipes.Error is not null)
            return BadRequest(recipes.Error);

        var category = new Category
        {
            Name = dto.Name,
            Description = dto.Description,
            Recipes = recipes.Value!
        };

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = category.Id }, ToDto(category));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, CategoryUpdateDto dto)
    {
        var category = await Query().FirstOrDefaultAsync(x => x.Id == id);
        if (category is null)
            return NotFound();

        var recipes = await GetRecipes(dto.RecipeIds);
        if (recipes.Error is not null)
            return BadRequest(recipes.Error);

        category.Name = dto.Name;
        category.Description = dto.Description;
        category.Recipes = recipes.Value!;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _context.Categories.FirstOrDefaultAsync(x => x.Id == id);
        if (category is null)
            return NotFound();

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    private IQueryable<Category> Query() => _context.Categories.Include(x => x.Recipes);

    private async Task<(List<Recipe>? Value, string? Error)> GetRecipes(List<int> recipeIds)
    {
        var ids = recipeIds.Distinct().ToList();
        var recipes = await _context.Recipes.Where(x => ids.Contains(x.Id)).ToListAsync();
        var missing = ids.Except(recipes.Select(x => x.Id)).ToList();
        return missing.Count > 0
            ? (null, $"Las recetas no existen: {string.Join(", ", missing)}.")
            : (recipes, null);
    }

    private static CategoryDTO ToDto(Category category) => new()
    {
        Id = category.Id,
        Name = category.Name,
        Description = category.Description,
        CreatedAtUtc = category.CreatedAtUtc,
        RecipeIds = category.Recipes.Select(x => x.Id).ToList()
    };
}