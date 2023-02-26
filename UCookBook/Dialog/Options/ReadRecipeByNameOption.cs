using UCookBook.Dialog.Interfaces;
using UCookBook.Dialog.Menus;
using UCookBook.Infrastructure;
using UCookBook.Strategies;

namespace UCookBook.Dialog.Options;

public class ReadRecipeByNameOption : IMenuOption
{
    private readonly DialogMenu _menu;
    private readonly RecipeStoreClient _recipeStoreClient;

    public ReadRecipeByNameOption(DialogMenu menu)
    {
        _menu = menu;
        _recipeStoreClient = new RecipeStoreClient(new HttpClient());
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

        return new ReadRecipeFallbackMessageStrategy(
            _recipeStoreClient.GetRecipeFromRecipeStoreByName(userInput).Result);
    }
}