using Application.Models;

namespace UCookBook.Infrastructure;

public class RecipeStoreResponse
{
    public RecipeStoreResponse()
    {
    }

    public RecipeStoreResponse(Recipe recipe)
    {
        Recipe = recipe;
    }

    public RecipeStoreResponse(RecipeStoreError recipeStoreError)
    {
        RecipeStoreError = recipeStoreError;
    }

    public Recipe? Recipe { get; init; }
    public RecipeStoreError? RecipeStoreError { get; }
}