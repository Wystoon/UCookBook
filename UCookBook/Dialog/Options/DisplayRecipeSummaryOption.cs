using Application.Builders;
using UCookBook.Dialog.Interfaces;
using UCookBook.Strategies;

namespace UCookBook.Dialog.Options;

public class DisplayRecipeSummaryOption : IMenuOption
{
    private readonly RecipeBuilder _recipeBuilder;

    public DisplayRecipeSummaryOption(RecipeBuilder recipeBuilder)
    {
        _recipeBuilder = recipeBuilder;
    }

    public Task<IStrategy?> ExecuteOption()
    {
        return Task.FromResult<IStrategy?>(new DisplayRecipeSummaryFallbackMessageStrategy(_recipeBuilder));
    }
}