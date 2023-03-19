namespace Api.Responses;

public class ErrorResponse
{
    public ErrorResponse(string errorType, string message)
    {
        ErrorType = errorType;
        Message = message;
    }

    public string ErrorType { get; }
    public string Message { get; }
}