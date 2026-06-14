using System.ComponentModel.DataAnnotations;
using Api.Responses;
using Application.Exceptions;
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
    private readonly ILogger<RecipeController> _logger;

    public RecipeController(IRecipeStoreRepository recipeStoreRepository, ILogger<RecipeController> logger)
    {
        _recipeStoreRepository = recipeStoreRepository;
        _logger = logger;
    }

    [HttpPost]
    [Route("recipe")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [SwaggerOperation(Tags = new[] { "Recipe addition process" })]
    public async Task<ActionResult> SaveRecipe([FromBody][Required] Recipe recipe)
    {
        try
        {
            _logger.LogInformation("SaveRecipe invoked");
            return Ok(await _recipeStoreRepository.SaveRecipe(recipe));
        }
        catch (RecipeStoreRepositoryException e)
        {
            _logger.LogError("Recipe");
            return StatusCode(500, $"Error: {e.Message}");
        }
    }

    [HttpGet]
    [Route("recipes/{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SwaggerOperation(Tags = new[] { "Recipe retrieving process" })]
    public async Task<ActionResult<Recipe>> GetRecipeById([FromRoute] int id)
    {
        _logger.LogInformation("GetRecipeById invoked");
        var response = await _recipeStoreRepository.GetRecipeById(id);

        if (response is not null) return response;

        _logger.LogError("Recipe not found by the provided id");
        return NotFound(
            new ErrorResponse("NotFound", $"Recipe with id: \"{id}\" has not been found"));
    }

    [HttpGet]
    [Route("recipes/{name}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SwaggerOperation(Tags = new[] { "Recipe retrieving process" })]
    public async Task<ActionResult<Recipe>> GetRecipeByName([FromRoute] string name)
    {
        _logger.LogInformation("GetRecipeByName invoked");
        var response = await _recipeStoreRepository.GetRecipeByName(name);

        if (response is not null) return response;

        _logger.LogError("Recipe not found by the provided name");
        return NotFound(
            new ErrorResponse("NotFound", $"Recipe with name: \"{name}\" has not been found"));
    }

    [HttpGet]
    [Route("recipes/search")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [SwaggerOperation(Tags = new[] { "Recipe retrieving process" })]
    public async Task<ActionResult<IEnumerable<Recipe>>> SearchPublicRecipes(
        [FromQuery] string? query,
        [FromQuery] string? requestedBy)
    {
        _logger.LogInformation("SearchPublicRecipes invoked for {RequestedBy} with {Query}", requestedBy, query);
        var response = await _recipeStoreRepository.SearchPublicRecipes(query, requestedBy);
        return Ok(response);
    }
}
