using Application.Models;

namespace Application.Repositories;

public interface IRecipeStoreRepository
{
    public Task SaveRecipeInRecipeStore(Recipe recipe);
}