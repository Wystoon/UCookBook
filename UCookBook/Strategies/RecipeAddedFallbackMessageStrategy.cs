namespace UCookBook.Strategies;

public class RecipeAddedFallbackMessageStrategy : IStrategy
{
    public void Execute()
    {
        Console.WriteLine("\n--- Recipe added! ---");
    }
}