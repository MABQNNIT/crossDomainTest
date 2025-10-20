using Star.CrossDomainTest.Common.Teleporter.DomainModel;

namespace Star.CrossDomainTest.Common.Teleporter.Export.Events
{
    public class ScriptExecutingEventArgs
    {
        public required Table Table { get; init; }
        public required string Query { get; init; }
    }
}
