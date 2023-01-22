using Application.Models;
using Application.Models.Context;
using Application.Models.Interfaces;
using Dapper;

namespace Application.Repositories;

public class RecipeStoreRepository : IRecipeStoreRepository
{
    private readonly DapperContext _context;

    public RecipeStoreRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task SaveRecipeInRecipeStore(Recipe recipe)
    {
        const string query = "INSERT INTO recipes (recipe_name) Values ($recipe_name) RETURNING id";

        var parameters = new DynamicParameters();
        parameters.Add("recipe_name", recipe.Name);

        using var connection = _context.CreateConnection();
        var recipeDbIndex = await connection.ExecuteScalarAsync(query, parameters);

        if (int.TryParse(recipeDbIndex.ToString(), out var parsedRecipeDbIndex))
        {
            const string ingredientsQuery =
                "INSERT INTO ingredients (recipe_id, ingredientName, ingredientWeight) Values ($recipe_id, $name, $weight)";
            const string spicesQuery =
                "INSERT INTO spices (recipe_id, spiceName, spiceWeight) Values ($recipe_id, $name, $weight)";

            if (recipe.Ingredients.Any())
            {
                foreach (var ingredient in recipe.Ingredients)
                {
                    await SaveRecipeContent(parsedRecipeDbIndex, ingredient, ingredientsQuery);
                }
            }

            if (recipe.Spices.Any())
            {
                foreach (var spice in recipe.Spices)
                {
                    await SaveRecipeContent(parsedRecipeDbIndex, spice, spicesQuery);
                }
            }
        }
    }

    private async Task SaveRecipeContent(int recipeDbIndex, IRecipeContent recipeContent, string query)
    {
        var parameters = new DynamicParameters();
        parameters.Add("recipe_id", recipeDbIndex);
        parameters.Add("name", recipeContent.GetName());
        parameters.Add("weight", recipeContent.GetWeight());

        using var connection = _context.CreateConnection();
        await connection.ExecuteAsync(query, parameters);
    }
}