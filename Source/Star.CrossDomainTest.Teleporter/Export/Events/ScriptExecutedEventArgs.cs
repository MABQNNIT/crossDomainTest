using Star.CrossDomainTest.Teleporter.DomainModel;

namespace Star.CrossDomainTest.Teleporter.Export.Events
{
    public class ScriptExecutedEventArgs
    {
        public required Table Table { get; init; }
        public required int NumberOfRows { get; init; }
        public required TimeSpan Duration { get; init; }
    }
}
