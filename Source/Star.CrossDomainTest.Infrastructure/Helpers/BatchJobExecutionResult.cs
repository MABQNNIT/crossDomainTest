using Star.Foundation.Framework.Cqs.BatchJob;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

public class BatchJobExecutionResult
{
    public BatchJobExecutionResult(ReturnCode returnCode, string logOutput)
    {
        ReturnCode = returnCode;
        LogOutput = logOutput;
    }

    public ReturnCode ReturnCode { get; }
    public string LogOutput { get; }
}