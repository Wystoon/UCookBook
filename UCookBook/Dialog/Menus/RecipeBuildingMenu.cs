using Application.Builders;
using UCookBook.Dialog.Interfaces;
using UCookBook.Dialog.Options;
using UCookBook.Infrastructure;

namespace UCookBook.Dialog.Menus;

public class RecipeBuildingMenu : DialogMenu
{
    private readonly RecipeBuilder _recipeBuilder = new();
    private readonly IRecipeStoreClient _recipeStoreClient;

    private const string MessageKey = "RecipeBuildingMessage";

    public RecipeBuildingMenu(IRecipeStoreClient recipeStoreClient)
    {
        _recipeStoreClient = recipeStoreClient;
    }

    protected override Dictionary<string, IMenuOption> GetMenuOptions()
    {
        return new Dictionary<string, IMenuOption>
        {
            { "1", new SetRecipeNameOption(_recipeBuilder) },
            { "2", new AddRecipeIngredientOption(_recipeBuilder) },
            { "3", new AddRecipeSpiceOption(_recipeBuilder) },
            { "d", new DisplayRecipeSummaryOption(_recipeBuilder) },
            { "0", new SaveRecipeAndExitOption(_recipeBuilder, this, _recipeStoreClient) },
            { "x", new ExitMenuOption(this) }
        };
    }

    protected override string GetMenuMessageKey()
    {
        return MessageKey;
    }
}