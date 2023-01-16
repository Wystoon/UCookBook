using UCookBook.Dialog.Interfaces;
using UCookBook.Strategies;
using UCookBook.Strategies.Interfaces;

namespace UCookBook.Dialog.Menus;

public abstract class DialogMenu : IMenuOption
{
    private IStrategy? _fallbackMessageStrategy;
    private IStrategy? _errorMessageStrategy;
    private bool _exitRequested;

    public virtual IStrategy? ExecuteOption()
    {
        do
        {
            Console.Clear();
            DisplayMenuOptions();
            _fallbackMessageStrategy?.Execute();
            SelectMenuOption();
        } while (!_exitRequested);

        return null;
    }

    private void SelectMenuOption()
    {
        var menuOptions = GetMenuOptions();
        var userInput = Console.ReadLine()!.ToLower();
        
        if (!menuOptions.TryGetValue(userInput, out var menuOption))
        {
            _errorMessageStrategy = new OptionDefinedIncorrectlyStrategy();
            ExecuteOption();
        }

        _fallbackMessageStrategy = menuOption?.ExecuteOption();
    }

    private void DisplayMenuOptions()
    {
        Console.WriteLine($"{MessageProvider.GetMessageFromJson("MenuUpperFrameMessage")}");
        Console.WriteLine($"{MessageProvider.GetMessageFromJson(GetMenuMessageKey())}");
        Console.WriteLine($"{MessageProvider.GetMessageFromJson("MenuLowerFrameMessage")}");

        if (_errorMessageStrategy is not null)
        {
            _errorMessageStrategy?.Execute();
            _errorMessageStrategy = null;
        }
    }

    protected abstract Dictionary<string, IMenuOption> GetMenuOptions();

    protected abstract string GetMenuMessageKey();

    public void Exit()
    {
        _exitRequested = true;
    }
}