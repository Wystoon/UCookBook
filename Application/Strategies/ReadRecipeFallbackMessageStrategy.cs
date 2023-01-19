using Application.Model;
using Application.Strategies.Interfaces;

namespace Application.Strategies;

public class ReadRecipeFallbackMessageStrategy : IStrategy
{
    private readonly Recipe _recipe;

    public ReadRecipeFallbackMessageStrategy(Recipe recipe)
    {
        _recipe = recipe;
    }

    public void Execute()
    {
        Console.WriteLine($"\nRecipe name: \n\n{_recipe.Name}");
        _recipe.DisplayRecipeContent(_recipe.Ingredients);
        _recipe.DisplayRecipeContent(_recipe.Spices);
    }
}