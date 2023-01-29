using Application.Builders;
using UCookBook.Dialog.Interfaces;
using UCookBook.Strategies;
using UCookBook.Strategies.Interfaces;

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
        return new DisplayRecipeSummaryFallbackMessageStrategy(_recipeBuilder);
    }
}