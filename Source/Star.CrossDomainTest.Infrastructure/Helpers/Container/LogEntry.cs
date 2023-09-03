using System.Text.Json.Serialization;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public class LogEntry
{
    [JsonPropertyName("@timestamp")]
    public DateTime Timestamp { get; set; }
    public string Level { get; set; }
    public string MessageTemplate { get; set; }
    public string Message { get; set; }
    public FieldsClass Fields { get; set; }

    public class FieldsClass
    {
        public string SourceContext { get; set; }
        public string Version { get; set; }
        public string ApplicationName { get; set; }
        public string EnvironmentName { get; set; }
        public string MachineName { get; set; }
        public string UserName { get; set; }
        public string Os { get; set; }
        public int ProcessId { get; set; }
        public string ProcessName { get; set; }
        public int ThreadId { get; set; }
    }
}