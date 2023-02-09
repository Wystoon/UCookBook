namespace UCookBook.Strategies;

public class ContinueRecipeAdditionFallbackMessageStrategy : IStrategy
{
    public void Execute()
    {
        Console.WriteLine("\nContinue then, please!");
    }
}