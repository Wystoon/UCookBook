using UCookBook.Infrastructure;

namespace UCookBook.Strategies;

public class RecipeNotFoundFallbackMessageStrategy : IStrategy
{
    private readonly RecipeStoreError? _recipeStoreError;

    public RecipeNotFoundFallbackMessageStrategy(RecipeStoreError? recipeStoreError)
    {
        _recipeStoreError = recipeStoreError;
    }

    public void Execute()
    {
        if (_recipeStoreError is null)
        {
            Console.WriteLine("\nRecipe not found, no details are obtainable at this time");
        }
        
        Console.WriteLine($"\n{_recipeStoreError!.ErrorType}: {_recipeStoreError.Message}");
    }
}