using System.ComponentModel.DataAnnotations;
using Application.Models;
using Application.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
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
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [SwaggerOperation(Tags = new[] { "Recipe addition process" })]
    public async Task<ActionResult> SaveRecipe([FromBody] [Required] Recipe recipe)
    {
        try
        {
            await _recipeStoreRepository.SaveRecipe(recipe);
            return Ok();
        }
        catch (SqliteException e)
        {
            return StatusCode(500, $"Error: {e.Message} SQLite error code:{e.SqliteErrorCode}");
        }
    }

    [HttpGet]
    [Route("recipes/{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [SwaggerOperation(Tags = new[] { "Recipe retrieving process" })]
    public async Task<ActionResult<Recipe>> GetRecipeById([FromRoute] int id)
    {
        try
        {
            return Ok(await _recipeStoreRepository.GetRecipeById(id));
        }
        catch (SqliteException e)
        {
            return StatusCode(e.SqliteErrorCode is 12 ? 404 : 500, e.Message);
        }
    }

    [HttpGet]
    [Route("recipes/{name}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [SwaggerOperation(Tags = new[] { "Recipe retrieving process" })]
    public async Task<ActionResult<Recipe>> GetRecipeByName([FromRoute] string name)
    {
        try
        {
            return Ok(await _recipeStoreRepository.GetRecipeByName(name));
        }
        catch (SqliteException e)
        {
            return StatusCode(e.SqliteErrorCode is 12 ? 404 : 500, e.Message);
        }
    }
}