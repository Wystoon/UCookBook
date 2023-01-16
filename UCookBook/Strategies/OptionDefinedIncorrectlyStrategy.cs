using UCookBook.Strategies.Interfaces;

namespace UCookBook.Strategies;

public class OptionDefinedIncorrectlyStrategy : IStrategy
{
    public void Execute()
    {
        Console.WriteLine("\nPlease, choose from one of the options");
    }
}