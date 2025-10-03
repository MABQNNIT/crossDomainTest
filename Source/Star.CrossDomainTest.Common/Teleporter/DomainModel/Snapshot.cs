namespace Star.CrossDomainTest.Common.Teleporter.DomainModel
{
    public struct Snapshot
    {
        public required string DatabaseName { get; init; }
        public required IEnumerable<TableData> Data { get; init; }
        public required IEnumerable<ForeignKeyRelation> Relations { get; init; }
    }
}
