using Application.Strategies.Interfaces;

namespace Application.Strategies;

public class OptionDefinedIncorrectlyStrategy : IStrategy
{
    public void Execute()
    {
        Console.WriteLine("\nPlease, choose from one of the options");
    }
}