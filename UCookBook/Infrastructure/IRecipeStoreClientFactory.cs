namespace UCookBook.Infrastructure;

public interface IRecipeStoreClientFactory
{
    public RecipeStoreClient CreateRecipeStoreClient();
}