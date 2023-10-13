namespace Star.CrossDomainTest.Infrastructure.Helpers;

public interface IBatchJob
{
    string Name { get; }
    Guid CorrelationId { get; }
    Task<BatchJobExecutionResult> Execute(IContainerEnvironmentBuilder containerEnvironmentBuilder);
}