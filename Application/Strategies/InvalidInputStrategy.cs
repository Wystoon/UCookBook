using Application.Strategies.Interfaces;

namespace Application.Strategies;

public class InvalidInputStrategy : IStrategy
{
    public void Execute()
    {
        Console.WriteLine("Please, type in a number");
    }
}