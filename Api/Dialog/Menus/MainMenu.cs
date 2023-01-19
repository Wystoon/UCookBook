using UCookBook.Dialog.Interfaces;
using UCookBook.Dialog.Options;

namespace UCookBook.Dialog.Menus;

public class MainMenu : DialogMenu
{
    private const string MessageKey = "MainMenuMessage";

    protected override Dictionary<string, IMenuOption> GetMenuOptions()
    {
        return new Dictionary<string, IMenuOption>
        {
            { "1", new RecipeReadingMenu() },
            { "2", new RecipeBuildingMenu() },
            { "x", new ExitMenuOption(this) }
        };
    }

    protected override string GetMenuMessageKey()
    {
        return MessageKey;
    }
}