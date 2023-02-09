using Application.Builders.Interfaces;
using UCookBook.Dialog.Interfaces;
using UCookBook.Strategies;

namespace UCookBook.Dialog.Options;

public class AddRecipeIngredientOption : IMenuOption
{
    private readonly IRecipeBuilder _recipeBuilder;

    public AddRecipeIngredientOption(IRecipeBuilder recipeBuilder)
    {
        _recipeBuilder = recipeBuilder;
    }

    public Task<IStrategy?> ExecuteOption()
    {
        Console.WriteLine("Name your ingredient:");
        var ingredientName = Console.ReadLine();
        Console.WriteLine($"How much {ingredientName} (in grams):");
        var ingredientWeight = int.Parse(Console.ReadLine() ?? string.Empty);
        _recipeBuilder.AddIngredient(ingredientName, ingredientWeight);
        return Task.FromResult<IStrategy?>(new AddIngredientFallbackMessageStrategy(_recipeBuilder));
    }
}