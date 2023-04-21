namespace UCookBook.Infrastructure;

public interface IRecipeStoreClientFactory
{
    public IRecipeStoreClient CreateRecipeStoreClient();
}