using UCookBook.Infrastructure;
using UCookBook.Model;

namespace UCookBook.Repositories;

public class RecipeStoreRepository
{
    public static void SaveRecipeInRecipeStore(Recipe recipe)
    {
        var recipeDbIndex = RecipeStoreDbClient.SaveRecipe(recipe);

        if (recipe.Ingredients == null) return;
        foreach (var ingredient in recipe.Ingredients)
        {
            RecipeStoreDbClient.SaveRecipeIngredients(recipeDbIndex, ingredient);
        }

        if (recipe.Spices == null) return;
        foreach (var spice in recipe.Spices)
        {
            RecipeStoreDbClient.SaveRecipeSpices(recipeDbIndex, spice);
        }
    }
}