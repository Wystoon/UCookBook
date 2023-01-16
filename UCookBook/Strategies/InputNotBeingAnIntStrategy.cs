using UCookBook.Dialog.Menus;
using UCookBook.Dialog.Options;
using UCookBook.Strategies.Interfaces;

namespace UCookBook.Strategies;

public class InputNotBeingAnIntStrategy : IStrategy
{
    private readonly string _userInput;
    private readonly DialogMenu _dialogMenu;

    public InputNotBeingAnIntStrategy(string userInput, DialogMenu dialogMenu)
    {
        _userInput = userInput;
        _dialogMenu = dialogMenu;
    }

    public void Execute()
    {
        if (_userInput.Equals("x"))
        {
            new ExitMenuOption(_dialogMenu).ExecuteOption();
        }

        Console.WriteLine("Please, type in a number");
    }
}