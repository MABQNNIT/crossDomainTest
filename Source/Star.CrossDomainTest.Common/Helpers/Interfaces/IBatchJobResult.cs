using Star.Foundation.Framework.Cqs.BatchJob;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;

public interface IBatchJobResult// : IActionCompletedResult
{
    public ReturnCode ReturnCode { get; }
    public Guid CorrelationId { get; }
}
