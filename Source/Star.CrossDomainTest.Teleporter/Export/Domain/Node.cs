using Star.CrossDomainTest.Teleporter.DomainModel;

namespace Star.CrossDomainTest.Teleporter.Export.Domain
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
