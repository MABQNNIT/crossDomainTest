using Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;
using Star.Foundation.Framework.Cqs.BatchJob;

namespace Star.CrossDomainTest.Infrastructure.Helpers.BatchJob;

internal class BatchJobCompletedResult : IBatchJobResult
{
    //private readonly IEventMonitor _eventMonitor;
    //private readonly IContainerEnvironment _environment;
    //private readonly string _stdOut;

    public BatchJobCompletedResult(ReturnCode returnCode, Guid correlationId)
    {
        ReturnCode = returnCode;
        CorrelationId = correlationId;
    }

    public ReturnCode ReturnCode { get; }

    public Guid CorrelationId { get; }
}