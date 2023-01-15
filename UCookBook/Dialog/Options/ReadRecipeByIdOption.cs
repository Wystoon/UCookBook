using UCookBook.Dialog.Interfaces;
using UCookBook.Infrastructure;
using UCookBook.Strategies;
using UCookBook.Strategies.Interfaces;

namespace UCookBook.Dialog.Options;

public class ReadRecipeByIdOption : IMenuOption
{
    public IStrategy ExecuteOption()
    {
        Console.WriteLine("Type in recipe's id:");
        return new ReadRecipeFallbackMessageStrategy(
            RecipeStoreDbClient.ReadRecipeById(Convert.ToInt32(Console.ReadLine())));
    }
}