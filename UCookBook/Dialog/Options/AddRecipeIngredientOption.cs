using Application.Builders.Interfaces;
using UCookBook.Dialog.Interfaces;
using UCookBook.Strategies;
using UCookBook.Strategies.Interfaces;

namespace UCookBook.Dialog.Options;

public class AddRecipeIngredientOption : IMenuOption
{
    private readonly IRecipeBuilder _recipeBuilder;

    public AddRecipeIngredientOption(IRecipeBuilder recipeBuilder)
    {
        _recipeBuilder = recipeBuilder;
    }

    public IStrategy ExecuteOption()
    {
        Console.WriteLine("Name your ingredient:");
        var ingredientName = Console.ReadLine();
        Console.WriteLine($"How much {ingredientName} (in grams):");
        var ingredientWeight = int.Parse(Console.ReadLine() ?? string.Empty);
        _recipeBuilder.AddIngredient(ingredientName, ingredientWeight);
        return new AddIngredientFallbackMessageStrategy(_recipeBuilder);
    }
}