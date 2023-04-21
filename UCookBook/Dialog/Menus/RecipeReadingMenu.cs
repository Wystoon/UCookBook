using UCookBook.Dialog.Interfaces;
using UCookBook.Dialog.Options;
using UCookBook.Infrastructure;

namespace UCookBook.Dialog.Menus;

public class RecipeReadingMenu : DialogMenu
{
    private readonly IRecipeStoreClient _recipeStoreClient;

    private const string MessageKey = "RecipeReadingMessage";

    public RecipeReadingMenu(IRecipeStoreClient recipeStoreClient)
    {
        _recipeStoreClient = recipeStoreClient;
    }

    protected override string GetMenuMessageKey()
    {
        return MessageKey;
    }

    protected override Dictionary<string, IMenuOption> GetMenuOptions()
    {
        return new Dictionary<string, IMenuOption>
        {
            { "1", new ReadRecipeByIdOption(this, _recipeStoreClient) },
            { "2", new ReadRecipeByNameOption(this, _recipeStoreClient) },
            { "x", new ExitMenuOption(this) }
        };
    }
}