namespace Star.CrossDomainTest.Tests;

public class FieldsWithData : LogEntry.FieldsClass, ICanValidate
{
    public string CorrelationId { get; set; }
    public string RequestPath { get; set; }
    public int StatusCode { get; set; }
    public LogData? Data { get; set; }
    public bool IsValid => Data != null;

    public FieldsWithData(string sourceContext, string version, string applicationName, string environmentName, string machineName, string userName, string os, int processId, string processName, int threadId) : base(sourceContext, version, applicationName, environmentName, machineName, userName, os, processId, processName, threadId)
    {
    }

}