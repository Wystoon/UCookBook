using Application.Builders.Interfaces;
using UCookBook.Strategies.Interfaces;

namespace UCookBook.Strategies;

public class AddSpiceFallbackMessageStrategy : IStrategy
{
    private readonly IRecipeBuilder _recipeBuilder;

    public AddSpiceFallbackMessageStrategy(IRecipeBuilder recipeBuilder)
    {
        _recipeBuilder = recipeBuilder;
    }

    public void Execute()
    {
        Console.WriteLine(
            $"\nSpice added: {_recipeBuilder.GetSpices().Last().GetNameAndWeightString()}\n\nWhat's next?");
    }
}