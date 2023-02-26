using Application.Exceptions;
using Application.Models;
using Application.Models.Context;
using Application.Models.DTO;
using Application.Models.Interfaces;
using Dapper;
using Microsoft.Data.Sqlite;

namespace Application.Repositories;

public class RecipeStoreRepository : IRecipeStoreRepository
{
    private readonly IDbContext _context;

    public RecipeStoreRepository(IDbContext context)
    {
        _context = context;
    }

    public RecipeStoreRepository()
    {
    }

    public async Task SaveRecipe(Recipe recipe)
    {
        const string query = "INSERT INTO recipes (recipeName) Values (@recipeName) RETURNING id";

        var parameters = new DynamicParameters();
        parameters.Add("recipeName", recipe.Name);

        using var connection = _context.CreateConnection();

        try
        {
            var recipeDbIndex = await connection.ExecuteScalarAsync(query, parameters);

            if (int.TryParse(recipeDbIndex.ToString(), out var parsedRecipeDbIndex))
            {
                const string ingredientsQuery =
                    "INSERT INTO ingredients (recipeId, ingredientName, ingredientWeight) Values ($recipeId, $name, $weight)";
                const string spicesQuery =
                    "INSERT INTO spices (recipeId, spiceName, spiceWeight) Values ($recipeId, $name, $weight)";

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
        catch (SqliteException e)
        {
            throw new RecipeStoreRepositoryException($"Error: {e.Message} SQLite error code:{e.SqliteErrorCode}");
        }
    }

    public async Task<Recipe> GetRecipeById(int id)
    {
        const string query = @"
            SELECT 
                recipeName as Name 
            FROM 
                recipes 
            WHERE id = @id
            LIMIT 1;

            SELECT
                ingredientName as Name,
                ingredientWeight as Weight
            FROM
                ingredients
            WHERE recipeId = @id;

            SELECT
                spiceName as Name,
                spiceWeight as Weight
            FROM
                spices
            WHERE recipeId = @id;
        ";

        var parameters = new DynamicParameters();
        parameters.Add("id", id);

        var connection = _context.CreateConnection();

        try
        {
            var multiResult = await connection.QueryMultipleAsync(query, parameters);
            var recipesRow = multiResult.Read<RecipeRow>().FirstOrDefault();
            
            //check for null/empty, in controller return 204
            
            var ingredientsRow = multiResult.Read<IngredientsRow>()
                .Select(r => new Ingredient { Name = r.Name, Weight = r.Weight }).ToList();
            var spicesRow = multiResult.Read<SpicesRow>()
                .Select(r => new Spice { Name = r.Name, Weight = r.Weight }).ToList();

            return new Recipe(recipesRow?.Name, ingredientsRow, spicesRow);
        }
        catch (SqliteException e)
        {
            if (e.SqliteErrorCode is 12)
            {
                throw new RecipeNotFoundException(e.Message);
            }
            return null!;
        }
    }

    public async Task<Recipe?> GetRecipeByName(string name)
    {
        const string query = @"
            SELECT 
                r.recipeName as Name,
                i.ingredientName as Name,
                i.ingredientWeight as Weight,
                s.spiceName as Name,
                s.spiceWeight as Weight
            FROM 
                recipes r
            JOIN ingredients i
            ON r.id = i.recipeId
            JOIN spices s
            ON r.id = s.recipeId
            WHERE recipeName = @recipeName
        ";

        var parameters = new DynamicParameters();
        parameters.Add("recipeName", name);

        var connection = _context.CreateConnection();

        try
        {
            var rawRecipe = await connection.QueryAsync<Recipe, Ingredient, Spice, Recipe>(
                sql: query,
                map: (recipe, ingredient, spice) =>
                {
                    recipe.Ingredients.Add(ingredient);
                    recipe.Spices.Add(spice);
                    return recipe;
                },
                param: parameters,
                splitOn: "Name");
            IEnumerable<Recipe?> result = rawRecipe.GroupBy(r => r.Id).Select(g =>
            {
                var groupedRecipe = g.First();
                groupedRecipe.Ingredients = g.Select(r => r.Ingredients.Single()).DistinctBy(i => i.Name).ToList();
                groupedRecipe.Spices = g.Select(r => r.Spices.Single()).DistinctBy(s => s.Name).ToList();
                return groupedRecipe;
            });

            return result.FirstOrDefault();
        }
        catch (SqliteException e)
        {
            if (e.SqliteErrorCode is 12)
            {
                throw new RecipeNotFoundException(e.Message);
            }
            return null!;
        }
    }

    private async Task SaveRecipeContent(int recipeDbIndex, IRecipeContent recipeContent, string query)
    {
        var parameters = new DynamicParameters();
        parameters.Add("recipeId", recipeDbIndex);
        parameters.Add("name", recipeContent.Name);
        parameters.Add("weight", recipeContent.Weight);

        using var connection = _context.CreateConnection();
        await connection.ExecuteAsync(query, parameters);
    }
}