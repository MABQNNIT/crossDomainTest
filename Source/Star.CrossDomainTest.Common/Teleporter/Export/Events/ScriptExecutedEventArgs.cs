using Star.CrossDomainTest.Common.Teleporter.DomainModel;

namespace Star.CrossDomainTest.Common.Teleporter.Export.Events
{
    public class ScriptExecutedEventArgs
    {
        public required Table Table { get; init; }
        public required int NumberOfRows { get; init; }
        public required TimeSpan Duration { get; init; }
    }
}
