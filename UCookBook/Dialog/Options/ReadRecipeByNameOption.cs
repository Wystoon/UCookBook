using UCookBook.Dialog.Interfaces;
using UCookBook.Dialog.Menus;
using UCookBook.Infrastructure;
using UCookBook.Strategies;

namespace UCookBook.Dialog.Options;

public class ReadRecipeByNameOption : IMenuOption
{
    private readonly DialogMenu _menu;
    private readonly RecipeStoreClient _recipeStoreClient;
    
    private const string BaseUrl = "https://localhost:7292/";

    public ReadRecipeByNameOption(DialogMenu menu)
    {
        _menu = menu;
        _recipeStoreClient = new RecipeStoreClient(new HttpClient { BaseAddress = new Uri(BaseUrl) });
    }

    public async Task<IStrategy?> ExecuteOption()
    {
        Console.WriteLine("Type in recipe's name:");
        var userInput = Console.ReadLine();

        if (userInput?.ToLower() is "x")
        {
            return await new ExitMenuOption(_menu).ExecuteOption();
        }

        if (userInput is null) return new InvalidInputStrategy();

        var clientResponse = await _recipeStoreClient.GetRecipeFromRecipeStoreByName(userInput);

        if (clientResponse?.Recipe != null)
        {
            return new ReadRecipeFallbackMessageStrategy(clientResponse.Recipe);
        }

        return new RecipeNotFoundFallbackMessageStrategy(clientResponse?.RecipeStoreError!);
    }
}