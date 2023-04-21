using UCookBook.Dialog.Interfaces;
using UCookBook.Dialog.Menus;
using UCookBook.Infrastructure;
using UCookBook.Strategies;

namespace UCookBook.Dialog.Options;

public class ReadRecipeByNameOption : IMenuOption
{
    private readonly DialogMenu _menu;
    private readonly IRecipeStoreClient _recipeStoreClient;

    public ReadRecipeByNameOption(DialogMenu menu, IRecipeStoreClient recipeStoreClient)
    {
        _menu = menu;
        _recipeStoreClient = recipeStoreClient;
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