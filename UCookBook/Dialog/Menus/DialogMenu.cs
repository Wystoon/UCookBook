using UCookBook.Dialog.Interfaces;
using UCookBook.Strategies.Interfaces;

namespace UCookBook.Dialog.Menus;

public abstract class DialogMenu : IMenuOption
{
    private IStrategy? _fallbackMessageStrategy;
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
        if (!menuOptions.TryGetValue(Console.ReadLine()!.ToLower(), out var menuOption))
        {
            throw new NotImplementedException("Action does not exists");
        }

        _fallbackMessageStrategy = menuOption.ExecuteOption();
    }

    private void DisplayMenuOptions()
    {
        Console.WriteLine($"{MessageProvider.GetMessageFromJson("MenuUpperFrameMessage")}");
        Console.WriteLine($"{MessageProvider.GetMessageFromJson(GetMenuMessageKey())}");
        Console.WriteLine($"{MessageProvider.GetMessageFromJson("MenuLowerFrameMessage")}");
    }

    protected abstract Dictionary<string, IMenuOption> GetMenuOptions();

    protected abstract string GetMenuMessageKey();

    public void Exit()
    {
        _exitRequested = true;
    }
}