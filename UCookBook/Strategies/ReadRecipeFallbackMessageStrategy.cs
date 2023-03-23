using Application.Models;

namespace UCookBook.Strategies;

public class ReadRecipeFallbackMessageStrategy : IStrategy
{
    private readonly Recipe _recipe;

    public ReadRecipeFallbackMessageStrategy(Recipe recipe)
    {
        _recipe = recipe;
    }

    public void Execute()
    {
        Console.WriteLine($"\nRecipe's name: \n\n{_recipe.Name}");
        Console.WriteLine($"\nRecipe's id: \n\n{_recipe.Id}");
        _recipe.DisplayRecipeContent(_recipe.Ingredients);
        _recipe.DisplayRecipeContent(_recipe.Spices);
    }
}