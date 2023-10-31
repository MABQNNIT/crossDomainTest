using Star.Foundation.Framework.Cqs.BatchJob;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

public interface IBatchJobResult// : IActionCompletedResult
{
    public ReturnCode ReturnCode { get; }
    public Guid CorrelationId { get; }
}
