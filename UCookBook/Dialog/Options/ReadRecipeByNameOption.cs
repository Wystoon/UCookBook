using UCookBook.Dialog.Interfaces;
using UCookBook.Infrastructure;
using UCookBook.Strategies;
using UCookBook.Strategies.Interfaces;

namespace UCookBook.Dialog.Options;

public class ReadRecipeByNameOption : IMenuOption
{
    public IStrategy ExecuteOption()
    {
        Console.WriteLine("Type in recipe's name:");
        return new ReadRecipeFallbackMessageStrategy(
            RecipeStoreDbClient.ReadRecipeByName(Console.ReadLine())!);
    }
}