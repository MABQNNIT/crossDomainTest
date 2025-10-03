namespace Star.CrossDomainTest.Common.Teleporter.DomainModel
{
    public record ForeignKeyRelation
    {
        public required string ForeignKeyName { get; init; }
        public required Table ParentTable { get; init; }
        public required string ParentColumn { get; init; }
        public required Table ReferencingTable { get; init; }
        public required string ReferencingColumn { get; init; }
    }
}
