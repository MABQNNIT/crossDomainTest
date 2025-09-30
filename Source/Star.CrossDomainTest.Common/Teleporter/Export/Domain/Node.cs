using Star.CrossDomainTest.Common.Teleporter.DomainModel;

namespace Star.CrossDomainTest.Common.Teleporter.Export.Domain
{
    internal class Node
    {
        public required QueryDefinition QueryDefinition { get; init; }
        public required Table Table { get; init; }
        public required List<Table> Chain { get; init; }

        public required List<Node> ChildNodes { get; init; }
        public required int Level { get; init; }

        public override string ToString()
        {
            return string.Join(" --> ", Chain);
        }
    }
}
