namespace Star.CrossDomainTest.Infrastructure.Helpers.Exceptions;

public class ServiceCallFailedException : Exception
{
    public ServiceCallFailedException(string endpoint, int errorCode, string errorMessage, string details)
        : base($"Error {errorCode} when calling {endpoint}: {errorMessage}: {details}")
    {
        Endpoint = endpoint;
        ErrorCode = errorCode;
        ErrorMessage = errorMessage;
        Details = details;
    }

    public string Endpoint { get; }
    public int ErrorCode { get; }
    public string ErrorMessage { get; }
    public string Details { get; }
}