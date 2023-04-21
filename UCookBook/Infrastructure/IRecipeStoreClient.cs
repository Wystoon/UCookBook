using Application.Models;

namespace UCookBook.Infrastructure;

public interface IRecipeStoreClient
{
    public Task<RecipeStoreResponse> SaveRecipeInRecipeStore(Recipe recipe);
    public Task<RecipeStoreResponse> GetRecipeFromRecipeStoreById(int id);
    public Task<RecipeStoreResponse?> GetRecipeFromRecipeStoreByName(string name);
}