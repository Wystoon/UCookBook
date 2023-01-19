using Application.Infrastructure;
using Application.Strategies;
using Application.Strategies.Interfaces;
using UCookBook.Dialog.Interfaces;
using UCookBook.Dialog.Menus;

namespace UCookBook.Dialog.Options;

public class ReadRecipeByNameOption : IMenuOption
{
    private readonly DialogMenu _menu;
    
    public ReadRecipeByNameOption(DialogMenu menu)
    {
        _menu = menu;
    }

    public IStrategy ExecuteOption()
    {
        Console.WriteLine("Type in recipe's name:");
        var userInput = Console.ReadLine();
        
        if (userInput?.ToLower() is "x")
        {
            return new ExitMenuOption(_menu).ExecuteOption();
        }
        
        return new ReadRecipeFallbackMessageStrategy(
            RecipeStoreDbClient.ReadRecipeByName(userInput));
    }
}