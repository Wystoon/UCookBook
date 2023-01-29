using Application.Builders.Interfaces;
using Application.Models.Interfaces;
using UCookBook.Strategies.Interfaces;

namespace UCookBook.Strategies;

public class DisplayRecipeSummaryFallbackMessageStrategy : IStrategy
{
    private readonly IRecipeBuilder _recipeBuilder;

    public DisplayRecipeSummaryFallbackMessageStrategy(IRecipeBuilder recipeBuilder)
    {
        _recipeBuilder = recipeBuilder;
    }

    public void Execute()
    {
        Console.WriteLine($"\nRecipe name: \n\n{_recipeBuilder.GetName()}");

        DisplayRecipeContent(_recipeBuilder.GetIngredients());
        DisplayRecipeContent(_recipeBuilder.GetSpices());

        Console.WriteLine("\nWhat's next?");
    }

    private static void DisplayRecipeContent(IReadOnlyCollection<IRecipeContent> recipeContents)
    {
        if (!recipeContents.Any()) return;
        Console.WriteLine(
            $"\n\n{recipeContents.First().GetType().Name}s:\n");
        foreach (var component in recipeContents)
        {
            Console.WriteLine($"{component.GetNameAndWeightString()}");
        }
    }
}