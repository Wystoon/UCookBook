using Application.Builders.Interfaces;
using UCookBook.Dialog.Interfaces;
using UCookBook.Strategies;

namespace UCookBook.Dialog.Options;

public class AddRecipeSpiceOption : IMenuOption
{
    private readonly IRecipeBuilder _recipeBuilder;

    public AddRecipeSpiceOption(IRecipeBuilder recipeBuilder)
    {
        _recipeBuilder = recipeBuilder;
    }

    public Task<IStrategy?> ExecuteOption()
    {
        Console.WriteLine("Name your spice:");
        var spiceName = Console.ReadLine();
        Console.WriteLine($"How much {spiceName} (in grams):");
        var spiceWeight = int.Parse(Console.ReadLine() ?? string.Empty);
        _recipeBuilder.AddSpice(spiceName, spiceWeight);
        return Task.FromResult<IStrategy?>(new AddSpiceFallbackMessageStrategy(_recipeBuilder));
    }
}