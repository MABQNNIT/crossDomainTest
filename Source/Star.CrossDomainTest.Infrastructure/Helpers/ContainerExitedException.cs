namespace Star.CrossDomainTest.Infrastructure.Helpers;

public class ContainerExitedException : Exception
{
    public ContainerExitedException(string? message) : base(message)
    {
    }
}