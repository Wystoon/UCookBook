using UCookBook.Dialog.Interfaces;
using UCookBook.Dialog.Options;
using UCookBook.Infrastructure;

namespace UCookBook.Dialog.Menus;

public class MainMenu : DialogMenu
{
    private readonly IRecipeStoreClientFactory _recipeStoreClientFactory = new RecipeStoreClientFactory();

    private const string MessageKey = "MainMenuMessage";

    protected override Dictionary<string, IMenuOption> GetMenuOptions()
    {
        var recipeStoreClient = _recipeStoreClientFactory.CreateRecipeStoreClient();
        
        return new Dictionary<string, IMenuOption>
        {
            { "1", new RecipeReadingMenu(recipeStoreClient) },
            { "2", new RecipeBuildingMenu(recipeStoreClient) },
            { "x", new ExitMenuOption(this) }
        };
    }

    protected override string GetMenuMessageKey()
    {
        return MessageKey;
    }
}