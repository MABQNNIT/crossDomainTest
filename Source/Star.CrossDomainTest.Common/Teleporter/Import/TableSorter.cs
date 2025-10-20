using Star.CrossDomainTest.Common.Teleporter.DomainModel;

namespace Star.CrossDomainTest.Common.Teleporter.Import
{
    internal class TableSorter
    {
        public static IEnumerable<string> GetSortOrder(IEnumerable<ForeignKeyRelation> relations)
        {
            // Step 1: Collect all unique tables from the relations
            HashSet<string> allTables = new();
            foreach (var relation in relations)
            {
                allTables.Add(relation.ParentTable.ToString());
                allTables.Add(relation.ReferencingTable.ToString());
            }

            // Step 2: Build adjacency list (dependency graph) and in-degree count
            Dictionary<string, List<string>> graph = allTables.ToDictionary(t => t, t => new List<string>());
            Dictionary<string, int> inDegree = allTables.ToDictionary(t => t, t => 0);

            foreach (var relation in relations)
            {
                graph[relation.ParentTable.ToString()].Add(relation.ReferencingTable.ToString());
                inDegree[relation.ReferencingTable.ToString()]++;
            }

            // Step 3: Identify tables with zero dependencies (in-degree == 0)
            Queue<string> queue = new(allTables.Where(t => inDegree[t] == 0));
            List<string> sortedTables = new();

            // Step 4: Process nodes in topological order
            while (queue.Count > 0)
            {
                string table = queue.Dequeue();
                sortedTables.Add(table);

                foreach (var dependent in graph[table])
                {
                    inDegree[dependent]--;
                    if (inDegree[dependent] == 0)
                    {
                        queue.Enqueue(dependent);
                    }
                }
            }

            // Step 5: Detect cycles (if sorting result doesn't include all tables)
            if (sortedTables.Count != allTables.Count)
            {
                //throw new InvalidOperationException("Cyclic dependency detected in table relations.");
            }

            return sortedTables;
        }
    }
}
