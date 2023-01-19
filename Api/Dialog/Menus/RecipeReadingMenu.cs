using UCookBook.Dialog.Interfaces;
using UCookBook.Dialog.Options;

namespace UCookBook.Dialog.Menus;

public class RecipeReadingMenu : DialogMenu
{
    private const string MessageKey = "RecipeReadingMessage";

    protected override string GetMenuMessageKey()
    {
        return MessageKey;
    }

    protected override Dictionary<string, IMenuOption> GetMenuOptions()
    {
        return new Dictionary<string, IMenuOption>
        {
            { "1", new ReadRecipeByIdOption(this) },
            { "2", new ReadRecipeByNameOption(this) },
            { "x", new ExitMenuOption(this) }
        };
    }
}