using Application.Builders.Interfaces;
using Application.Model.Interfaces;
using Application.Strategies.Interfaces;

namespace Application.Strategies;

public class DisplayRecipeSummaryFallbackMessage : IStrategy
{
    private readonly IRecipeBuilder _recipeBuilder;

    public DisplayRecipeSummaryFallbackMessage(IRecipeBuilder recipeBuilder)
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
        if (recipeContents.Any())
        {
            Console.WriteLine(
                $"\n\n{recipeContents.First().GetType().Name}s:\n");
            foreach (var component in recipeContents)
            {
                Console.WriteLine($"{component.GetWeight()}g of {component.GetName()}");
            }
        }
    }
}