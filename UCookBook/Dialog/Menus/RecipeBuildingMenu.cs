using Application.Builders;
using UCookBook.Dialog.Interfaces;
using UCookBook.Dialog.Options;

namespace UCookBook.Dialog.Menus;

public class RecipeBuildingMenu : DialogMenu
{
    private readonly RecipeBuilder _recipeBuilder = new();
    private const string MessageKey = "RecipeBuildingMessage";

    protected override Dictionary<string, IMenuOption> GetMenuOptions()
    {
        return new Dictionary<string, IMenuOption>
        {
            { "1", new SetRecipeNameOption(_recipeBuilder) },
            { "2", new AddRecipeIngredientOption(_recipeBuilder) },
            { "3", new AddRecipeSpiceOption(_recipeBuilder) },
            { "d", new DisplayRecipeSummaryOption(_recipeBuilder) },
            { "0", new SaveRecipeAndExitOption(_recipeBuilder, this) },
            { "x", new ExitMenuOption(this) }
        };
    }

    protected override string GetMenuMessageKey()
    {
        return MessageKey;
    }
}