using Application.Builders.Interfaces;
using Application.Strategies.Interfaces;

namespace Application.Strategies;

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
            $"\nSpice added: {_recipeBuilder.GetSpices().Last().GetWeight()}g of {_recipeBuilder.GetSpices().Last().GetName()}\n\nWhat's next?");
    }
}