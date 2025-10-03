using System.Text;
using Star.CrossDomainTest.Common.Teleporter.Export.Domain;

namespace Star.CrossDomainTest.Common.Teleporter.Export
{
    internal class HierarchyVisualizer
    {
        public string Visualize(Node hierarchy)
        {
            StringBuilder builder = new StringBuilder();
            Do(hierarchy, builder, 0);

            string output = builder.ToString();

            return output;
        }

        private void Do(Node node, StringBuilder builder, int indentation)
        {
            builder.AppendLine(new string(' ', indentation) + node.Table.ToStringWithBrackets());

            foreach (var childNode in node.ChildNodes)
            {
                Do(childNode, builder, indentation + 2);
            }
        }
    }
}
