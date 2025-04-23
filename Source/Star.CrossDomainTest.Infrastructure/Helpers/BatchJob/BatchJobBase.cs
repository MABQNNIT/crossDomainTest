using Star.CrossDomainTest.Infrastructure.Helpers.EventMonitor;
using Star.CrossDomainTest.Infrastructure.Helpers.Exceptions;
using Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;
using Star.Foundation.Framework.Cqs.BatchJob;

namespace Star.CrossDomainTest.Infrastructure.Helpers.BatchJob;

public abstract class BatchJobBase : IBatchJob
{
    private readonly ICorrelationIdCollector _correlationIdCollector;

    protected BatchJobBase(ICorrelationIdCollector correlationIdCollector)
    {
        _correlationIdCollector = correlationIdCollector;
    }

    public abstract string Name { get; }

    protected abstract BuildBatchJobContainerDelegate? GetBatchJobContainer(IContainerEnvironment environment);

    public Guid CorrelationId { get; } = Guid.NewGuid();

    public async Task<BatchJobExecutionResult> Execute(IContainerEnvironment environment)
    {
        _correlationIdCollector.AddCorrelationId(CorrelationId);

        BuildBatchJobContainerDelegate? buildContainer = GetBatchJobContainer(environment);
        if (buildContainer is null)
        {
            throw new ArgumentException($"Container for batchjob '{Name}' not added to {nameof(ContainerEnvironmentBuilder)}");
        }
        throw new NotImplementedException();
        //await using (IContainer container = buildContainer(Name, CorrelationId))
        //{
        //    ReturnCode returnCode = await ExecuteBatchJob(container);
        //    (string Stdout, string Stderr) logs = await container.GetLogsAsync();

        //    return new BatchJobExecutionResult(returnCode, logs.Stdout, CorrelationId);
        //}
    }

    private static async Task<ReturnCode> ExecuteBatchJob(IContainer container)
    {
        throw new NotImplementedException();
        //await container.StartAsync();
        //long exitCode = await container.GetExitCodeAsync();
        //var logs = await container.GetLogsAsync();

        //var result = new ContainerExecutionResult(exitCode, logs.Stdout);
        //ReturnCode returnCode = (ReturnCode)result.ExitCode;

        //if (returnCode != ReturnCode.Success)
        //{
        //    throw new BatchJobFailedException(result.Stdout);
        //}

        //return returnCode;
    }
}