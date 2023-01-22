using Application.Builders.Interfaces;
using UCookBook.Dialog.Interfaces;
using UCookBook.Strategies;
using UCookBook.Strategies.Interfaces;

namespace UCookBook.Dialog.Options;

public class SetRecipeNameOption : IMenuOption
{
    private readonly IRecipeBuilder _recipeBuilder;

    public SetRecipeNameOption(IRecipeBuilder recipeBuilder)
    {
        _recipeBuilder = recipeBuilder;
    }

    public IStrategy ExecuteOption()
    {
        Console.WriteLine("Name your recipe:");
        var recipeName = Console.ReadLine();
        _recipeBuilder.SetName(recipeName);
        return new SetRecipeNameFallbackMessageStrategy(_recipeBuilder);
    }
}