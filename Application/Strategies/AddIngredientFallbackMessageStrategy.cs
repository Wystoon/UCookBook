using Application.Builders.Interfaces;
using Application.Strategies.Interfaces;

namespace Application.Strategies;

public class AddIngredientFallbackMessageStrategy : IStrategy
{
    private readonly IRecipeBuilder _recipeBuilder;

    public void Execute()
    {
        Console.WriteLine(
            $"\nIngredient added: {_recipeBuilder.GetIngredients().Last().GetWeight()}g of {_recipeBuilder.GetIngredients().Last().GetName()}\n\nWhat's next?");
    }

    public AddIngredientFallbackMessageStrategy(IRecipeBuilder recipeBuilder)
    {
        _recipeBuilder = recipeBuilder;
    }
}