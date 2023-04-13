namespace UCookBook.Infrastructure;

public class RecipeStoreClientFactory : IRecipeStoreClientFactory
{
    public RecipeStoreClient CreateRecipeStoreClient()
    {
        return new RecipeStoreClient(
            new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7292/")
            });
    }
}