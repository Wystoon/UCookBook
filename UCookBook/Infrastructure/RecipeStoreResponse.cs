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

    public Recipe? Recipe { get; }
    public RecipeStoreError? RecipeStoreError { get; }
    public int RecipeId { get; set; }
}