using UCookBook.Strategies.Interfaces;

namespace UCookBook.Dialog.Interfaces;

public interface IMenuOption
{
    public IStrategy? ExecuteOption();
}