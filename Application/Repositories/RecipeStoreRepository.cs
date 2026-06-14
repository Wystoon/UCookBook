using Application.Exceptions;
using Application.Models;
using Application.Models.Context;
using Application.Models.DTO;
using Application.Models.Interfaces;
using Dapper;

namespace Application.Repositories;

public class RecipeStoreRepository : IRecipeStoreRepository
{
    private readonly IDbContext _context;

    public RecipeStoreRepository(IDbContext context)
    {
        _context = context;
    }

    public async Task<Recipe?> SaveRecipe(Recipe recipe)
    {
        const string query = "INSERT INTO recipes (recipeName) Values (@recipeName) RETURNING id";

        var parameters = new DynamicParameters();
        parameters.Add("recipeName", recipe.Name);

        using var connection = _context.CreateConnection();

        int? recipeDbIndex = await connection.ExecuteScalarAsync<int>(query, parameters);

        if (recipeDbIndex is null)
        {
            throw new RecipeStoreRepositoryException("Recipe has not been saved");
        }

        const string ingredientsQuery =
            "INSERT INTO ingredients (recipeId, ingredientName, ingredientWeight) Values ($recipeId, $name, $weight)";
        const string spicesQuery =
            "INSERT INTO spices (recipeId, spiceName, spiceWeight) Values ($recipeId, $name, $weight)";

        if (recipe.Ingredients.Any())
        {
            foreach (var ingredient in recipe.Ingredients)
            {
                await SaveRecipeContent(recipeDbIndex.Value, ingredient, ingredientsQuery);
            }
        }

        if (recipe.Spices.Any())
        {
            foreach (var spice in recipe.Spices)
            {
                await SaveRecipeContent(recipeDbIndex.Value, spice, spicesQuery);
            }
        }

        recipe.Id = recipeDbIndex.Value;

        return recipe;
    }

    public async Task<Recipe?> GetRecipeById(int id)
    {
        const string query = @"
            SELECT 
                recipeName as Name,
                id as Id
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

        var multiResult = await connection.QueryMultipleAsync(query, parameters);
        var recipesRow = multiResult.Read<RecipeRow>().FirstOrDefault();

        if (recipesRow is null)
        {
            return null;
        }

        var ingredientsRow = multiResult.Read<IngredientsRow>()
            .Select(r => new Ingredient { Name = r.Name, Weight = r.Weight }).ToList();
        var spicesRow = multiResult.Read<SpicesRow>()
            .Select(r => new Spice { Name = r.Name, Weight = r.Weight }).ToList();

        return new Recipe(recipesRow.Name, ingredientsRow, spicesRow, recipesRow.Id);
    }

    public async Task<Recipe?> GetRecipeByName(string name)
    {
        const string query = @"
            SELECT
                r.recipeName as Name,
                r.id as Id,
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

        var rawRecipeListed = rawRecipe.ToList();

        if (rawRecipeListed.FirstOrDefault()?.Name is null)
        {
            return null;
        }

        IEnumerable<Recipe?> result = rawRecipeListed.GroupBy(r => r.Id).Select(g =>
        {
            var groupedRecipe = g.First();
            groupedRecipe.Id = g.First().Id;
            groupedRecipe.Ingredients = g.Select(r => r.Ingredients.Single()).DistinctBy(i => i.Name).ToList();
            groupedRecipe.Spices = g.Select(r => r.Spices.Single()).DistinctBy(s => s.Name).ToList();
            return groupedRecipe;
        });

        return result.FirstOrDefault();
    }

    public async Task<IEnumerable<Recipe>> SearchPublicRecipes(string? search, string? requestedBy)
    {
        var filter = string.IsNullOrWhiteSpace(search)
            ? "1 = 1"
            : $"LOWER(r.recipeName) LIKE LOWER('%{search}%')";

        var query = $@"
            SELECT
                r.recipeName as Name,
                r.id as Id,
                r.isPublic as IsPublic,
                r.ownerEmail as OwnerEmail
            FROM recipes r
            WHERE {filter}
            ORDER BY r.recipeName;
        ";

        var connection = _context.CreateConnection();
        var recipes = await connection.QueryAsync<Recipe>(query);

        _ = requestedBy;
        return recipes;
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
