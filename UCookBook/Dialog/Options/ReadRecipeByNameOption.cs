using UCookBook.Dialog.Interfaces;
using UCookBook.Dialog.Menus;
using UCookBook.HttpClient;
using UCookBook.Strategies;
using UCookBook.Strategies.Interfaces;

namespace UCookBook.Dialog.Options;

public class ReadRecipeByNameOption : IMenuOption
{
    private readonly DialogMenu _menu;
    private readonly RecipeStoreClient _recipeStoreClient;

    public ReadRecipeByNameOption(DialogMenu menu)
    {
        _menu = menu;
        _recipeStoreClient = new RecipeStoreClient();
    }

    public IStrategy ExecuteOption()
    {
        Console.WriteLine("Type in recipe's name:");
        var userInput = Console.ReadLine();

        if (userInput?.ToLower() is "x")
        {
            return new ExitMenuOption(_menu).ExecuteOption();
        }

        if (userInput is null) return new InvalidInputStrategy();

        return new ReadRecipeFallbackMessageStrategy(
            _recipeStoreClient.GetRecipeFromRecipeStoreByName(userInput).Result);
    }
}