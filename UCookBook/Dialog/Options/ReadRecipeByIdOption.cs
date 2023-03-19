using UCookBook.Dialog.Interfaces;
using UCookBook.Dialog.Menus;
using UCookBook.Infrastructure;
using UCookBook.Strategies;

namespace UCookBook.Dialog.Options;

public class ReadRecipeByIdOption : IMenuOption
{
    private readonly DialogMenu _menu;
    private readonly RecipeStoreClient _recipeStoreClient;

    private const string BaseUrl = "https://localhost:7292/";

    public ReadRecipeByIdOption(DialogMenu menu)
    {
        _menu = menu;
        _recipeStoreClient = new RecipeStoreClient(new HttpClient { BaseAddress = new Uri(BaseUrl) });
    }

    public async Task<IStrategy?> ExecuteOption()
    {
        Console.WriteLine("Type in recipe's id:");

        var userInput = Console.ReadLine()?.ToLower();

        if (userInput is "x")
        {
            return await new ExitMenuOption(_menu).ExecuteOption();
        }

        if (!int.TryParse(userInput, out var userInputParsed)) return new InvalidInputStrategy();

        var clientResponse = await _recipeStoreClient.GetRecipeFromRecipeStoreById(userInputParsed);

        if (clientResponse?.Recipe != null)
        {
            return new ReadRecipeFallbackMessageStrategy(clientResponse.Recipe);
        }

        return new RecipeNotFoundFallbackMessageStrategy(clientResponse?.RecipeStoreError!);
    }
}