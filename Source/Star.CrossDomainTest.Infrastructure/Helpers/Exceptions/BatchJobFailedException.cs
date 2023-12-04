namespace Star.CrossDomainTest.Infrastructure.Helpers.Exceptions;

public class BatchJobFailedException : Exception
{
    public BatchJobFailedException(string? message) : base(message)
    {
    }
}