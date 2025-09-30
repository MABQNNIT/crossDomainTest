using System.Text;
using Star.CrossDomainTest.Common.Teleporter.DomainModel;

namespace Star.CrossDomainTest.Common.Teleporter.Export.Domain
{
    internal record QueryDefinition
    {
        public required Table Table { get; init; }
        public required List<Join> Joins { get; init; }
        public required string CprColumnName { get; init; }
        public string GetScript(QueryType type)
        {
            StringBuilder builder = new StringBuilder();
            switch (type)
            {
                case QueryType.Select:
                    builder.AppendLine($"SELECT {Table.Alias}.* FROM {Table.ToStringWithBrackets()} {Table.Alias}");
                    break;
                case QueryType.Delete:
                    builder.AppendLine($"DELETE {Table.Alias} FROM {Table.ToStringWithBrackets()} {Table.Alias}");
                    break;
                default:
                    throw new NotSupportedException();
            }

            var parentTable = Table;
            foreach (var join in Joins)
            {
                builder.AppendLine($"JOIN {join.Table.ToStringWithBrackets()} {join.Table.Alias} ON {parentTable.Alias}.[{join.ReferencingColumn}] = {join.Table.Alias}.[{join.ParentColumn}]");
                parentTable = join.Table;
            }

            var personTable = Joins.LastOrDefault()?.Table ?? Table;
            builder.AppendLine($"WHERE {personTable.Alias}.{CprColumnName} = @Cpr");

            return builder.ToString();
        }
    }
}
