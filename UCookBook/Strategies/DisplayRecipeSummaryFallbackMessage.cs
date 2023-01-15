using UCookBook.Builders.Interfaces;
using UCookBook.Model.Interfaces;
using UCookBook.Strategies.Interfaces;

namespace UCookBook.Strategies;

public class DisplayRecipeSummaryFallbackMessage : IStrategy
{
    private readonly IRecipeBuilder _recipeBuilder;

    public DisplayRecipeSummaryFallbackMessage(IRecipeBuilder recipeBuilder)
    {
        _recipeBuilder = recipeBuilder;
    }

    public void Execute()
    {
        var isIngredientsNotEmpty = _recipeBuilder.GetIngredients().Any();
        var isSpicesNotEmpty = _recipeBuilder.GetSpices().Any();

        Console.WriteLine($"\nRecipe name: \n\n{_recipeBuilder.GetName()}");
        if (isIngredientsNotEmpty)
        {
            DisplayRecipeContent(_recipeBuilder.GetIngredients());
        }

        if (isSpicesNotEmpty)
        {
            DisplayRecipeContent(_recipeBuilder.GetSpices());
        }

        Console.WriteLine("\nWhat's next?");
    }
    
    // if should be moved to DisplayRecipeContent / empty collection should be handled

    private static void DisplayRecipeContent(IReadOnlyCollection<IRecipeContent> recipeContents)
    {
        Console.WriteLine(
            $"\n\n{recipeContents.First().GetType().Name}s:\n");
        foreach (var component in recipeContents)
        {
            Console.WriteLine($"{component.GetWeight()}g of {component.GetName()}");
        }
    }
}