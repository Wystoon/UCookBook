using UCookBook.Strategies;

namespace UCookBook.Dialog.Interfaces;

public interface IMenuOption
{
    public Task<IStrategy?> ExecuteOption();
}