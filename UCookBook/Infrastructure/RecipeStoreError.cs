namespace UCookBook.Infrastructure;

public class RecipeStoreError
{
    public RecipeStoreError(string? errorType, string? message)
    {
        ErrorType = errorType;
        Message = message;
    }

    public string? ErrorType { get; set; }
    public string? Message { get; set; }
}