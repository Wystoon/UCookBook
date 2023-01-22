using Application.Builders.Interfaces;
using UCookBook.Strategies.Interfaces;

namespace UCookBook.Strategies;

public class SetRecipeNameFallbackMessageStrategy : IStrategy
{
    private readonly IRecipeBuilder _recipeBuilder;

    public void Execute()
    {
        Console.WriteLine($"\nRecipe named: {_recipeBuilder.GetName()}\n\nWhat's next?");
    }

    public SetRecipeNameFallbackMessageStrategy(IRecipeBuilder recipeBuilder)
    {
        _recipeBuilder = recipeBuilder;
    }
}