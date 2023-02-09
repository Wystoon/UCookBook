namespace Application.Exceptions;

public class RecipeStoreRepositoryException : Exception
{
    public RecipeStoreRepositoryException(string message) : base(message)
    {
    }
}