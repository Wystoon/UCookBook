using Application.Builders.Interfaces;
using UCookBook.Dialog.Interfaces;
using UCookBook.Strategies;

namespace UCookBook.Dialog.Options;

public class SetRecipeNameOption : IMenuOption
{
    private readonly IRecipeBuilder _recipeBuilder;

    public SetRecipeNameOption(IRecipeBuilder recipeBuilder)
    {
        _recipeBuilder = recipeBuilder;
    }

    public Task<IStrategy?> ExecuteOption()
    {
        Console.WriteLine("Name your recipe:");
        var recipeName = Console.ReadLine();
        _recipeBuilder.SetName(recipeName);
        return Task.FromResult<IStrategy?>(new SetRecipeNameFallbackMessageStrategy(_recipeBuilder));
    }
}