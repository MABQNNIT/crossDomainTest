namespace Star.CrossDomainTest.Infrastructure.Helpers.Exceptions;

public class ContainerExitedException : Exception
{
    public ContainerExitedException(string? message) : base(message)
    {
    }

    public ContainerExitedException(string message, Exception innerException) : base(message, innerException)
    {
    }
}