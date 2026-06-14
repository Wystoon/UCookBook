using Application.Models;

namespace Application.Repositories;

public interface IRecipeStoreRepository
{
    public Task<Recipe?> SaveRecipe(Recipe recipe);
    public Task<Recipe?> GetRecipeById(int id);
    public Task<Recipe?> GetRecipeByName(string name);
    public Task<IEnumerable<Recipe>> SearchPublicRecipes(string? search, string? requestedBy);
}
