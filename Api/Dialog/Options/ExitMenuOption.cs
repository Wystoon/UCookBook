using Application.Strategies.Interfaces;
using UCookBook.Dialog.Interfaces;
using UCookBook.Dialog.Menus;

namespace UCookBook.Dialog.Options;

public class ExitMenuOption : IMenuOption
{
    private readonly DialogMenu _menu;

    public ExitMenuOption(DialogMenu menu)
    {
        _menu = menu;
    }

    public IStrategy ExecuteOption()
    {
        _menu.Exit();
        return null!;
    }
}