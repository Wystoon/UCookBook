namespace UCookBook.Infrastructure;

public class RecipeStoreClientFactory : IRecipeStoreClientFactory
{
    public IRecipeStoreClient CreateRecipeStoreClient()
    {
        return new RecipeStoreClient(
            new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7292/")
            });
    }
}