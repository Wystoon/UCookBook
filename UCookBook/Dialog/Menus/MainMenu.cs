using UCookBook.Dialog.Interfaces;
using UCookBook.Dialog.Options;
using UCookBook.Infrastructure;

namespace UCookBook.Dialog.Menus;

public class MainMenu : DialogMenu
{
    private readonly RecipeStoreClient _recipeStoreClient = new();

    private const string MessageKey = "MainMenuMessage";

    protected override Dictionary<string, IMenuOption> GetMenuOptions()
    {
        return new Dictionary<string, IMenuOption>
        {
            { "1", new RecipeReadingMenu(_recipeStoreClient) },
            { "2", new RecipeBuildingMenu(_recipeStoreClient) },
            { "x", new ExitMenuOption(this) }
        };
    }

    protected override string GetMenuMessageKey()
    {
        return MessageKey;
    }
}