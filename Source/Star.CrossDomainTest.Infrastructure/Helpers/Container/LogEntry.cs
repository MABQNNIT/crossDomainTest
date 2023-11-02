using System.Text.Json.Serialization;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public class LogEntry_old
{
    public LogEntry_old(DateTime timestamp, string level, string messageTemplate, string message, FieldsClass fields)
    {
        Timestamp = timestamp;
        Level = level;
        MessageTemplate = messageTemplate;
        Message = message;
        Fields = fields;
    }

    [JsonPropertyName("@timestamp")]
    public DateTime Timestamp { get; }
    public string Level { get; }
    public string MessageTemplate { get; }
    public string Message { get; }
    public FieldsClass Fields { get; }

    public class FieldsClass
    {
        public FieldsClass(string sourceContext, string version, string applicationName, string environmentName, string machineName, string userName, string os, int processId, string processName, int threadId)
        {
            SourceContext = sourceContext;
            Version = version;
            ApplicationName = applicationName;
            EnvironmentName = environmentName;
            MachineName = machineName;
            UserName = userName;
            Os = os;
            ProcessId = processId;
            ProcessName = processName;
            ThreadId = threadId;
        }

        public string SourceContext { get; }
        public string Version { get; }
        public string ApplicationName { get; }
        public string EnvironmentName { get; }
        public string MachineName { get; }
        public string UserName { get; }
        public string Os { get; }
        public int ProcessId { get; }
        public string ProcessName { get; }
        public int ThreadId { get; }
    }
}