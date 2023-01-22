using UCookBook.Strategies.Interfaces;

namespace UCookBook.Strategies;

public class InvalidInputStrategy : IStrategy
{
    public void Execute()
    {
        Console.WriteLine("Please, type in a number");
    }
}