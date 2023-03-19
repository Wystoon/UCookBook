using UCookBook.Infrastructure;

namespace UCookBook.Strategies;

public class RecipeNotFoundFallbackMessageStrategy : IStrategy
{
    private readonly RecipeStoreError _recipeStoreError;

    public RecipeNotFoundFallbackMessageStrategy(RecipeStoreError recipeStoreError)
    {
        _recipeStoreError = recipeStoreError;
    }

    public void Execute()
    {
        Console.WriteLine($"\n{_recipeStoreError.ErrorType}: {_recipeStoreError.Message}");
    }
}