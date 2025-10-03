using Star.CrossDomainTest.Common.Teleporter.DomainModel;
using Star.CrossDomainTest.Common.Teleporter.Export.Domain;

namespace Star.CrossDomainTest.Common.Teleporter.Export
{
    internal class HierarchyOptimizer
    {
        public void Optimize(Node hierarchy, IEnumerable<ForeignKeyRelation> relations)
        {
            var tablesReferencingPersonTable = relations
                .Where(x => x.ParentTable.Equals(hierarchy.Table))
                .Select(x => x.ReferencingTable)
                .ToHashSet();

            foreach (var childNode in hierarchy.ChildNodes)
            {
                Traverse(childNode, tablesReferencingPersonTable);


            }




        }

        private void Traverse(Node node, IEnumerable<Table> tablesReferencingPersonTable)
        {
            var childNodesToRemove = new List<Node>();

            foreach (var childNode in node.ChildNodes)
            {
                if (tablesReferencingPersonTable.Contains(childNode.Table))
                {
                    childNodesToRemove.Add(childNode);
                }
                else
                {
                    Traverse(childNode, tablesReferencingPersonTable);
                }
            }

            foreach (var childNode in childNodesToRemove)
            {
                node.ChildNodes.Remove(childNode);
            }
        }
    }
}
