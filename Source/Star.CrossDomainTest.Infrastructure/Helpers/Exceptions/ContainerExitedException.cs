namespace Star.CrossDomainTest.Infrastructure.Helpers.Exceptions;

public class ContainerExitedException : Exception
{
    public ContainerExitedException(string? message) : base(message)
    {
    }
}