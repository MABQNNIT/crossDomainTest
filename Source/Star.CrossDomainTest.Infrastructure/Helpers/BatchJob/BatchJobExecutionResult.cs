using Star.Foundation.Framework.Cqs.BatchJob;

namespace Star.CrossDomainTest.Infrastructure.Helpers.BatchJob;

public class BatchJobExecutionResult
{
    public BatchJobExecutionResult(ReturnCode returnCode, string logOutput, Guid correlationId)
    {
        ReturnCode = returnCode;
        LogOutput = logOutput;
        CorrelationId = correlationId;
    }

    public ReturnCode ReturnCode { get; }
    public string LogOutput { get; }
    public Guid CorrelationId { get; }
}