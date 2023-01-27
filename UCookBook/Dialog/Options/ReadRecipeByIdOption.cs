using UCookBook.Dialog.Interfaces;
using UCookBook.Dialog.Menus;
using UCookBook.HttpClient;
using UCookBook.Strategies;
using UCookBook.Strategies.Interfaces;

namespace UCookBook.Dialog.Options;

public class ReadRecipeByIdOption : IMenuOption
{
    private readonly DialogMenu _menu;
    private readonly RecipeStoreClient _recipeStoreClient;

    public ReadRecipeByIdOption(DialogMenu menu)
    {
        _menu = menu;
        _recipeStoreClient = new RecipeStoreClient();
    }

    public IStrategy ExecuteOption()
    {
        Console.WriteLine("Type in recipe's id:");

        var userInput = Console.ReadLine()?.ToLower();

        if (userInput is "x")
        {
            return new ExitMenuOption(_menu).ExecuteOption();
        }

        if (!int.TryParse(userInput, out var userInputParsed)) return new InvalidInputStrategy();

        return new ReadRecipeFallbackMessageStrategy(
            _recipeStoreClient.GetRecipeFromRecipeStoreById(userInputParsed).Result);
    }
}