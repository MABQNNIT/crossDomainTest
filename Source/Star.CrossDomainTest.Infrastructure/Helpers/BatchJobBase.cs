using Star.Foundation.Framework.Cqs.BatchJob;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

public abstract class BatchJobBase : IBatchJob
{
    private readonly ICorrelationIdCollector _correlationIdCollector;

    protected BatchJobBase(ICorrelationIdCollector correlationIdCollector)
    {
        _correlationIdCollector = correlationIdCollector;
    }

    public abstract string Name { get; }

    public Guid CorrelationId { get; } = Guid.NewGuid();

    protected abstract IContainer GetContainer(IContainerEnvironmentBuilder environment, Guid correlationId);

    public async Task<BatchJobExecutionResult> Execute(IContainerEnvironmentBuilder environment)
    {
        _correlationIdCollector.AddCorrelationId(CorrelationId);

        await using (IContainer container = GetContainer(environment, CorrelationId))
        {
            ReturnCode returnCode = await ExecuteBatchJob(container);
            (string Stdout, string Stderr) logs = await container.GetLogsAsync();

            return new BatchJobExecutionResult(returnCode, logs.Stdout, CorrelationId);
        }
    }

    private static async Task<ReturnCode> ExecuteBatchJob(IContainer container)
    {
        await container.StartAsync();
        long exitCode = await container.GetExitCodeAsync();
        var logs = await container.GetLogsAsync();

        var result = new ContainerExecutionResult(exitCode, logs.Stdout);
        ReturnCode returnCode = (ReturnCode)result.ExitCode;

        if (returnCode != ReturnCode.Success)
        {
            throw new BatchJobFailedException(result.Stdout);
        }

        return returnCode;
    }
}