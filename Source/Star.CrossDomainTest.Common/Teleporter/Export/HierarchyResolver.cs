using Star.CrossDomainTest.Common.Teleporter.DomainModel;
using Star.CrossDomainTest.Common.Teleporter.Export.Domain;

namespace Star.CrossDomainTest.Common.Teleporter.Export
{
    internal class HierarchyResolver
    {
        public Node Resolve(IEnumerable<ForeignKeyRelation> relations, bool includeIndirectRelations, string rootTableName = "Person", string cprColumnName = "CivilRegistrationIdentifier")
        {
            List<Table> tables = GetAllTables(relations);
            var personTable = tables.Single(x => x.Name == rootTableName);

            var rootNode = new Node
            {
                QueryDefinition = new QueryDefinition { Table = personTable, Joins = [], CprColumnName = cprColumnName },
                Table = personTable,
                Chain = new List<Table> { personTable },
                ChildNodes = new List<Node>(),
                Level = 0
            };

            Iterate(rootNode, relations, tables, cprColumnName, includeIndirectRelations, new HashSet<Table> { personTable });

            return rootNode;
        }

        private bool ShouldBeTreatedAsLeaf(Table table)
        {
            if (table.Name.EndsWith("Type"))
            {
                return true;
            }

            if (table.Name.In("Alias", "Occupation"))
            {
                return true;
            }

            // Disse tabeller i Virksomhedsindsats skal ikke følges videre
            if (table.ToString().In("ExternalData.Company", "ExternalData.ProductionUnit", "ContactPerson.CompanyContactPerson", "CvArchive.Cv"/*, "ViewedCv.ViewedCv"*/))
            {
                return true;
            }

            return false;
        }

        private void Iterate(Node node, IEnumerable<ForeignKeyRelation> relations, List<Table> tables, string cprColumnName, bool includeIndirectRelations, HashSet<Table> visitedTables)
        {
            foreach (ForeignKeyRelation relation in relations.Where(x => x.ParentTable.Equals(node.Table)))
            {
                if (node.Chain.Contains(relation.ReferencingTable))
                {
                    continue;
                }

                var joins = node.QueryDefinition.Joins.ToList();
                joins.Insert(0, new Join { Table = relation.ParentTable, ParentColumn = relation.ParentColumn, ReferencingColumn = relation.ReferencingColumn });

                var childNode = new Node
                {
                    QueryDefinition = new QueryDefinition { Table = relation.ReferencingTable, Joins = joins, CprColumnName = cprColumnName },
                    Table = relation.ReferencingTable,
                    Chain = new List<Table>(node.Chain) { relation.ReferencingTable },
                    ChildNodes = new List<Node>(),
                    Level = node.Level + 1
                };

                node.ChildNodes.Add(childNode);
            }

            foreach (ForeignKeyRelation relation in relations.Where(x => x.ReferencingTable.Equals(node.Table)))
            {
                if (includeIndirectRelations || IsSpecialCaseForMedlemsskabstilknytning(relation)) //TODO: Find bedre løsning for dette
                {
                    if (node.Chain.Contains(relation.ParentTable))
                    {
                        continue;
                    }

                    var joins = node.QueryDefinition.Joins.ToList();
                    joins.Insert(0, new Join { Table = relation.ReferencingTable, ParentColumn = relation.ReferencingColumn, ReferencingColumn = relation.ParentColumn });

                    var childNode = new Node
                    {
                        QueryDefinition = new QueryDefinition { Table = relation.ParentTable, Joins = joins, CprColumnName = cprColumnName },
                        Table = relation.ParentTable,
                        Chain = new List<Table>(node.Chain) { relation.ParentTable },
                        ChildNodes = new List<Node>(),
                        Level = node.Level - 1
                    };

                    node.ChildNodes.Add(childNode);
                }
            }

            foreach (var childNode in node.ChildNodes)
            {
                if (!ShouldBeTreatedAsLeaf(childNode.Table))
                {
                    Iterate(childNode, relations, tables, cprColumnName, includeIndirectRelations, visitedTables);
                }
            }
        }

        private static bool IsSpecialCaseForMedlemsskabstilknytning(ForeignKeyRelation relation)
        {
            return relation.ParentTable.ToString() == "dbo.Person" && relation.ReferencingTable.ToString() == "dbo.CivilRegistrationIdentifierArchive";
        }

        private static List<Table> GetAllTables(IEnumerable<ForeignKeyRelation> foreignKeyRelations)
        {
            return foreignKeyRelations.SelectMany(x => new[] { x.ParentTable, x.ReferencingTable }).Distinct().ToList();
        }
    }
}
