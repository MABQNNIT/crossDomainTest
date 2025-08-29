namespace Star.CrossDomainTest.Common.Helpers.Exceptions;

public class BatchJobFailedException : Exception
{
    public BatchJobFailedException(string? message) : base(message)
    {
    }
}