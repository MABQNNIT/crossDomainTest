using Star.CrossDomainTest.Common.Helpers.BatchJob;
using Star.CrossDomainTest.Common.Helpers.Container;

namespace Star.CrossDomainTest.Common.Helpers.Interfaces;

public interface IBatchJob
{
    string Name { get; }
    Guid CorrelationId { get; }
    Task<BatchJobExecutionResult> Execute(IContainerEnvironment environment);
}