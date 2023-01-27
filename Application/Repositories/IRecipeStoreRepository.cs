using Application.Models;

namespace Application.Repositories;

public interface IRecipeStoreRepository
{
    public Task SaveRecipe(Recipe recipe);
    public Task<Recipe> GetRecipeById(int id);
    public Task<Recipe?> GetRecipeByName(string name);
}