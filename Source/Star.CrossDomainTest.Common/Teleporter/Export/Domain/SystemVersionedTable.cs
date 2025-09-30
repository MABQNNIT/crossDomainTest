namespace Star.CrossDomainTest.Common.Teleporter.Export.Domain
{
    internal record SystemVersionedTable
    {
        public required int FactObjectId { get; init; }
        public required string FactSchema { get; init; }
        public required string FactName { get; init; }
        public required string HistorySchema { get; init; }
        public required string HistoryName { get; init; }
        public required int HistoryObjectId { get; init; }
    }
}
