using Star.CrossDomainTest.Common.Teleporter.DomainModel;

namespace Star.CrossDomainTest.Common.Teleporter.Export
{
    internal class TableSorter
    {
        public List<Table> GetDeleteOrder(List<ForeignKeyRelation> relations)
        {
            if (relations == null) throw new ArgumentNullException(nameof(relations));

            // Saml alle tabeller der indgår i relationer
            var allTables = new HashSet<Table>();
            foreach (var r in relations)
            {
                allTables.Add(r.ParentTable);
                allTables.Add(r.ReferencingTable);
            }

            // Byg grafen: edge fra Barn -> Forælder (barn skal slettes før forælder)
            var adj = new Dictionary<Table, HashSet<Table>>();
            var indegree = new Dictionary<Table, int>();

            // Init strukturer
            foreach (var t in allTables)
            {
                adj[t] = new HashSet<Table>();
                indegree[t] = 0;
            }

            foreach (var r in relations)
            {
                var child = r.ReferencingTable;
                var parent = r.ParentTable;

                // IGNORÉR selvreferencer (T -> T), de påvirker ikke tabelrækkefølgen
                if (ReferenceEquals(child, parent) || child.Equals(parent))
                    continue;

                // Undgå dubletkanter
                if (adj[child].Add(parent))
                {
                    indegree[parent] = indegree[parent] + 1;
                }
            }

            // Saml alle noder med indegree 0 (kan slettes først) — brug sortering for deterministik
            var tableComparer = Comparer<Table>.Create((a, b) =>
            {
                var s = string.Compare(a.Schema, b.Schema, StringComparison.Ordinal);
                if (s != 0) return s;
                return string.Compare(a.Name, b.Name, StringComparison.Ordinal);
            });

            var zeroIn = new SortedSet<Table>(tableComparer);
            foreach (var (t, deg) in indegree)
            {
                if (deg == 0) zeroIn.Add(t);
            }

            var result = new List<Table>(allTables.Count);

            // Kahn's algorithm
            while (zeroIn.Count > 0)
            {
                // Tag den "første" for deterministisk rækkefølge
                var current = zeroIn.Min;
                zeroIn.Remove(current);
                result.Add(current);

                // "Fjern" current fra grafen
                foreach (var neighbor in adj[current])
                {
                    indegree[neighbor] = indegree[neighbor] - 1;
                    if (indegree[neighbor] == 0)
                    {
                        zeroIn.Add(neighbor);
                    }
                }
            }

            // Hvis vi ikke fik alle med, er der en cyklus
            if (result.Count != allTables.Count)
            {
                var remaining = indegree
                    .Where(kv => kv.Value > 0)
                    .Select(kv => kv.Key.ToStringWithBrackets())
                    .OrderBy(x => x)
                    .ToList();

                var message =
                    "Kan ikke bestemme sletterækkefølge pga. cykliske fremmednøgler (muligvis selvreferencer). " +
                    "Involverede tabeller: " + string.Join(", ", remaining);

                throw new InvalidOperationException(message);
            }

            return result;
        }
    }
}