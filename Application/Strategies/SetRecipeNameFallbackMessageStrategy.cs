using Application.Builders.Interfaces;
using Application.Strategies.Interfaces;

namespace Application.Strategies;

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