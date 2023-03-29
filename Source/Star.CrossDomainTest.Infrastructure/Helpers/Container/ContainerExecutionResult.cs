namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public class ContainerExecutionResult
{
    public ContainerExecutionResult(long exitCode, string stdOut)
    {
        ExitCode = exitCode;
        Stdout = stdOut;
    }

    public long ExitCode { get; }
    public string Stdout { get; }
}
