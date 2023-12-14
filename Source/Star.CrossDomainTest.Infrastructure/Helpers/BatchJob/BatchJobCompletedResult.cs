using Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;
using Star.Foundation.Framework.Cqs.BatchJob;

namespace Star.CrossDomainTest.Infrastructure.Helpers.BatchJob;

internal class BatchJobCompletedResult : IBatchJobResult
{
    public BatchJobCompletedResult(ReturnCode returnCode, Guid correlationId)
    {
        ReturnCode = returnCode;
        CorrelationId = correlationId;
    }

    public ReturnCode ReturnCode { get; }

    public Guid CorrelationId { get; }
}