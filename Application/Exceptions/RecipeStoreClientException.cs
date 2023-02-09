namespace Application.Exceptions;

public class RecipeStoreClientException : Exception
{
    public RecipeStoreClientException(string message) : base(message)
    {
    }
}