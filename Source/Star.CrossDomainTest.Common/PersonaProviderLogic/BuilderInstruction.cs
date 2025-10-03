using Star.Foundation.Framework.Security;
using System.Text;

namespace Star.CrossDomainTest.Common.PersonaProviderLogic
{
    public class BuilderInstruction
    {
        public required StarApplication? Application { get; init; }

        public required string MethodName { get; init; }
        public required string MethodId { get; init; }

        public required IEnumerable<ParameterValue> Parameters { get; init; }

        public override string ToString()
        {
            StringBuilder builder = new StringBuilder();
            if (Application is not null)
            {
                builder.Append($"In{Application}: ");
            }

            builder.Append(MethodName);
            builder.Append(" ");
            builder.Append(string.Join(", ", Parameters.Select(x => x.Value?.Wrap("\"", "\"") ?? "NULL")));
            return builder.ToString();
        }
    }
}