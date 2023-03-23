namespace UCookBook.Strategies;

public class RecipeAddedFallbackMessageStrategy : IStrategy
{
    private readonly int _recipeId;
    public RecipeAddedFallbackMessageStrategy(int recipeId)
    {
        _recipeId = recipeId;
    }
    public void Execute()
    {
        Console.WriteLine($"\n--- Recipe added with ID: {_recipeId} ---");
    }
}