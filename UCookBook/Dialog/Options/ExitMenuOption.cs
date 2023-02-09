using UCookBook.Dialog.Interfaces;
using UCookBook.Dialog.Menus;
using UCookBook.Strategies;

namespace UCookBook.Dialog.Options;

public class ExitMenuOption : IMenuOption
{
    private readonly DialogMenu _menu;

    public ExitMenuOption(DialogMenu menu)
    {
        _menu = menu;
    }

    public Task<IStrategy?> ExecuteOption()
    {
        _menu.Exit();
        return Task.FromResult<IStrategy?>(null);
    }
}