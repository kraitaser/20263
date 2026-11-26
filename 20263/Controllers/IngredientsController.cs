namespace _20263.Controllers;

using Microsoft.EntityFrameworkCore;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using _20263.Context;
using _20263.DTOs.Ingredients;
using _20263.Model;

[ApiController]
[Route("api/[controller]")]
public class IngredientsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper mapper;
    public IngredientsController(ApplicationDbContext context, IMapper mapper)
    {
        this._context = context;
        this.mapper = mapper;
    }
    [HttpGet]
    public async Task<ActionResult<List<IngredientDTO>>> Get()
    {
        var ingredients = await _context.Ingredients.ToListAsync();
        return mapper.Map<List<IngredientDTO>>(ingredients);
    }
    [HttpGet("{id:int}")]
    public async Task<ActionResult<IngredientDTO>> Get(int id)
    {
        var ingredient = await _context.Ingredients.FindAsync(id);
        if (ingredient == null)
        {
            return NotFound();
        }
        return mapper.Map<IngredientDTO>(ingredient);
    }
    [HttpGet("{name:alpha}")]
    public async Task<ActionResult<IngredientDTO>> Get(string name)
    {
        var ingredient = await _context.Ingredients.FirstOrDefaultAsync(i => i.Name == name);
        if (ingredient == null)
        {
            return NotFound();
        }
        return mapper.Map<IngredientDTO>(ingredient);
    }
    [HttpPost]
    public async Task<ActionResult<IngredientDTO>> Create(IngredientCreateDto ingredientCreateDto)
    {
        var ingredient = mapper.Map<Ingredient>(ingredientCreateDto);
        _context.Ingredients.Add(ingredient);
        await _context.SaveChangesAsync();
        var response = mapper.Map<IngredientDTO>(ingredient);
        return CreatedAtAction(nameof(Get), new { id = ingredient.Id }, response);
    }
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, IngredientUpdateDto ingredientUpdateDto)
    {
        var ingredient = await _context.Ingredients.FirstOrDefaultAsync(x => x.Id == id);
        if (ingredient == null)
        {
            return NotFound();
        }
        mapper.Map(ingredientUpdateDto, ingredient);
        await _context.SaveChangesAsync();
        return NoContent();
    }
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var ingredient = await _context.Ingredients.FirstOrDefaultAsync(x => x.Id == id);
        if (ingredient == null)
        {
            return NotFound();
        }

        var inUse = await _context.RecipeIngredients.AnyAsync(ri => ri.IngredientId == id);
        if (inUse)
        {
            return Conflict(new { message = "Ingrediente en uso" });
        }

        _context.Ingredients.Remove(ingredient);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}