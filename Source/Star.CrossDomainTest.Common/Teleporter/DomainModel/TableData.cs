namespace Star.CrossDomainTest.Common.Teleporter.DomainModel
{
    public record TableData
    {
        public required Table Table { get; init; }
        public required IEnumerable<IDictionary<string, FieldValue>> Rows { get; init; }
    }
}
