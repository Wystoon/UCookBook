using Application.Infrastructure;
using Application.Strategies;
using Application.Strategies.Interfaces;
using UCookBook.Dialog.Interfaces;
using UCookBook.Dialog.Menus;

namespace UCookBook.Dialog.Options;

public class ReadRecipeByIdOption : IMenuOption
{
    private readonly DialogMenu _menu;
    
    public ReadRecipeByIdOption(DialogMenu menu)
    {
        _menu = menu;
    }

    public IStrategy ExecuteOption()
    {
        Console.WriteLine("Type in recipe's id:");

        var userInput = Console.ReadLine()?.ToLower();
        
        if (userInput is "x")
        {
            return new ExitMenuOption(_menu).ExecuteOption();
        }

        if (int.TryParse(userInput, out var userInputParsed))
        {
            return new ReadRecipeFallbackMessageStrategy(
                RecipeStoreDbClient.ReadRecipeById(userInputParsed));
        }

        return new InvalidInputStrategy();
    }
}