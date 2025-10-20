using Star.CrossDomainTest.Common.Teleporter.Export.Domain;

namespace Star.CrossDomainTest.Common.Teleporter.Export
{
    internal class ScriptAssembler
    {
        public IEnumerable<QueryDefinition> GetQueryDefinitions(Node hierarchy)
        {
            return GetScript(hierarchy);
        }

        private static IEnumerable<QueryDefinition> GetScript(Node hierarchy)
        {
            return Flatten(hierarchy)
                .OrderByDescending(x => x.Joins.Count)
                .ToList();
        }

        private static IEnumerable<QueryDefinition> Flatten(Node node)
        {
            yield return node.QueryDefinition;

            foreach (var childNode in node.ChildNodes)
            {
                foreach (var script in Flatten(childNode))
                {
                    yield return script;
                }
            }
        }
    }
}
