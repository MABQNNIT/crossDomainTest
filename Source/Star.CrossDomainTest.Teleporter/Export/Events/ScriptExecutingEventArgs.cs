using Star.CrossDomainTest.Teleporter.DomainModel;

namespace Star.CrossDomainTest.Teleporter.Export.Events
{
    public class ScriptExecutingEventArgs
    {
        public required Table Table { get; init; }
        public required string Query { get; init; }
    }
}
