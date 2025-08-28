using Star.CrossDomainTest.Infrastructure.Helpers.BatchJob;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;

public interface IBatchJob
{
    string Name { get; }
    Guid CorrelationId { get; }
    Task<BatchJobExecutionResult> Execute(IContainerEnvironment environment);
}