namespace Star.CrossDomainTest.TestDataBuilder
{
    public class HistoryItem
    {
        public required string Cpr { get; init; }
        public required Persona Persona { get; set; }
    }
}
