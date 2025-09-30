using Star.CrossDomainTest.Common.Teleporter.DomainModel;

namespace Star.CrossDomainTest.Common.Teleporter.Export.Domain
{
    internal record Join
    {
        public required Table Table { get; init; }
        public required string ParentColumn { get; init; }
        public required string ReferencingColumn { get; init; }
    }
}
