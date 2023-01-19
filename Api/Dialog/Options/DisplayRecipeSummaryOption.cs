using Application.Builders;
using Application.Strategies;
using Application.Strategies.Interfaces;
using UCookBook.Dialog.Interfaces;

namespace UCookBook.Dialog.Options;

public class DisplayRecipeSummaryOption : IMenuOption
{
    private readonly RecipeBuilder _recipeBuilder;

    public DisplayRecipeSummaryOption(RecipeBuilder recipeBuilder)
    {
        _recipeBuilder = recipeBuilder;
    }

    public IStrategy ExecuteOption()
    {
        return new DisplayRecipeSummaryFallbackMessage(_recipeBuilder);
    }
}