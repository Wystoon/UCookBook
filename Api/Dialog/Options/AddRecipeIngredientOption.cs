using Application.Builders.Interfaces;
using Application.Strategies;
using Application.Strategies.Interfaces;
using UCookBook.Dialog.Interfaces;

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