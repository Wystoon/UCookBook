using Application.Model;
using Dapper;
using Microsoft.Data.Sqlite;

namespace Application.Infrastructure;

public static class RecipeStoreDbClient
{
    private const string ConnectionString =
        "Data Source = /Users/wysocj01/RiderProjects/UCookBook/Application/recipe_store";

    public static int SaveRecipe(Recipe recipe)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();

        var command = connection.CreateCommand();

        command.CommandText =
            "INSERT INTO recipes (recipe_name) Values ($recipe_name) RETURNING id";
        command.Parameters.AddWithValue("$recipe_name", recipe.Name);
        var recipeDbIndex = command.ExecuteScalar()?.ToString()!;

        connection.Close();

        return int.Parse(recipeDbIndex);
    }

    public static void SaveRecipeIngredients(int recipeDbIndex, Ingredient ingredient)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();

        var command = connection.CreateCommand();

        command.CommandText =
            "INSERT INTO ingredients (recipe_id, ingredientName, ingredientWeight) Values ($recipe_id, $name, $weight)";
        command.Parameters.AddWithValue("$recipe_id", recipeDbIndex);
        command.Parameters.AddWithValue("$name", ingredient.GetName());
        command.Parameters.AddWithValue("$weight", ingredient.GetWeight());
        command.ExecuteNonQuery();

        connection.Close();
    }

    public static void SaveRecipeSpices(int recipeDbIndex, Spice spice)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();

        var command = connection.CreateCommand();

        command.CommandText =
            "INSERT INTO spices (recipe_id, spiceName, spiceWeight) Values ($recipe_id, $name, $weight)";
        command.Parameters.AddWithValue("$recipe_id", recipeDbIndex);
        command.Parameters.AddWithValue("$name", spice.GetName());
        command.Parameters.AddWithValue("$weight", spice.GetWeight());
        command.ExecuteNonQuery();

        connection.Close();
    }

    public static Recipe ReadRecipeById(int id)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();

        const string sql = @"
            SELECT 
                recipe_name as Name 
            FROM 
                recipes 
            WHERE id = @id
            LIMIT 1;

            SELECT
                ingredientName as Name,
                ingredientWeight as Weight
            FROM
                ingredients
            WHERE recipe_id = @id;

            SELECT
                spiceName as Name,
                spiceWeight as Weight
            FROM
                spices
            WHERE recipe_id = @id;
        ";

        using var multiResult = connection.QueryMultiple(sql, new { id = id });

        var recipesRow = multiResult.Read<RecipeRow>().FirstOrDefault();
        var ingredientsRow = multiResult.Read<IngredientsRow>().Select(r => new Ingredient(r.Name, r.Weight)).ToList();
        var spicesRow = multiResult.Read<SpicesRow>().Select(r => new Spice(r.Name, r.Weight)).ToList();

        return new Recipe(recipesRow?.Name, spicesRow, ingredientsRow);
    }

    public static Recipe ReadRecipeByName(string? recipeName)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();

        const string sql = @"
            SELECT 
                r.recipe_name,
                i.ingredientName,
                i.ingredientWeight,
                s.spiceName,
                s.spiceWeight
            FROM 
                recipes r
            JOIN ingredients i
            ON r.id = i.recipe_id
            JOIN spices s
            ON r.id = s.recipe_id
            WHERE recipe_name = @recipe_name
        ";

        var parameters = new { recipe_name = recipeName };

        var recipeRow = connection.Query<Recipe, Ingredient, Spice, Recipe>(sql, (recipe, ingredient, spice) =>
        {
            recipe.Ingredients.Add(ingredient);
            recipe.Spices.Add(spice);
            return recipe;
        }, parameters, splitOn: "ingredientName, spiceName");
        var result = recipeRow.GroupBy(r => r.Id).Select(g =>
        {
            var groupedRecipe = g.First();
            groupedRecipe.Ingredients = g.Select(r => r.Ingredients.Single()).DistinctBy(i => i.GetName()).ToList();
            groupedRecipe.Spices = g.Select(r => r.Spices.Single()).DistinctBy(s => s.GetName()).ToList();
            return groupedRecipe;
        });

        var enumerable = result.ToList();

        var recipe = new Recipe
        {
            Name = enumerable.FirstOrDefault()?.Name,
            Ingredients = enumerable.FirstOrDefault()?.Ingredients ?? throw new ArgumentNullException(),
            Spices = enumerable.FirstOrDefault()?.Spices ?? throw new ArgumentNullException()
        };

        return recipe;
    }
}