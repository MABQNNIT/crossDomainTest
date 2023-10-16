namespace Star.CrossDomainTest.Tests;

public class LogEntry<TFieldType> : LogEntry where TFieldType : LogEntry.FieldsClass, ICanValidate
{
    public new TFieldType Fields { get; set; }

    public LogEntry(DateTime timestamp, string level, string messageTemplate, string message, TFieldType fields) : base(timestamp, level, messageTemplate, message, fields)
    {
        Fields = fields;
    }
}