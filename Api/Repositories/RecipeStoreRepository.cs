using Application.Infrastructure;
using Application.Model;

namespace UCookBook.Repositories;

public static class RecipeStoreRepository
{
    public static void SaveRecipeInRecipeStore(Recipe recipe)
    {
        var recipeDbIndex = RecipeStoreDbClient.SaveRecipe(recipe);

        if (recipe.Ingredients.Any())
        {
            foreach (var ingredient in recipe.Ingredients)
            {
                RecipeStoreDbClient.SaveRecipeIngredients(recipeDbIndex, ingredient);
            }
        }

        if (recipe.Spices.Any())
        {
            foreach (var spice in recipe.Spices)
            {
                RecipeStoreDbClient.SaveRecipeSpices(recipeDbIndex, spice);
            }
        }
    }
}