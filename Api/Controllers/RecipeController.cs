using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Application.Models;
using Application.Repositories;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Api.Controllers;

[ApiController]
[Route("v1")]
public class RecipeController : ControllerBase
{
    private readonly IRecipeStoreRepository _recipeStoreRepository;

    public RecipeController(IRecipeStoreRepository recipeStoreRepository)
    {
        _recipeStoreRepository = recipeStoreRepository;
    }

    [HttpPost]
    [Route("recipe")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [SwaggerOperation(Tags = new[] { "Recipe addition process" })]
    public async Task<IActionResult> SaveRecipe([FromBody] [Required] string recipeJson)
    {
        var recipe = JsonSerializer.Deserialize<Recipe>(recipeJson);

        try
        {
            await _recipeStoreRepository.SaveRecipeInRecipeStore(recipe);
            return Ok();
        }
        catch (Exception e)
        {
            return StatusCode(500, e.Message);
        }
    }
}