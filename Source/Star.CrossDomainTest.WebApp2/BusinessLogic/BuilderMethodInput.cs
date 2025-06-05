using Star.CrossDomainTest.WebApp.DomainModel;
using Star.CrossDomainTest.WebApp2.BusinessLogic;
using Star.Foundation.Framework.Security;
using System.Diagnostics;

namespace Star.CrossDomainTest.WebApp.BusinessLogic
{
    [DebuggerDisplay("{MethodName}")]
    public class BuilderMethodInput : ICloneable<BuilderMethodInput>
    {
        public required string MethodName { get; init; }
        public required string MethodId { get; init; }

        public required string? Description { get; init; }
        public required IEnumerable<ParameterValue> Parameters { get; init; }
        public required StarApplication? Application { get; init; }

        public BuilderMethodInput Clone()
        {
            return new BuilderMethodInput
            {
                MethodId = MethodId,
                MethodName = MethodName,
                Description = Description,
                Parameters = Parameters.Select(x => x.Clone()).ToArray(),
                Application = Application
            };
        }

        public override string ToString()
        {
            List<string> displayValues = new List<string>();

            foreach (var parameter in Parameters.Where(x => x.Value is not null))
            {
                if (parameter.Type.GetUnderlyingType().IsEnum)
                {
                    string name = parameter.Type.GetCodeListItems().Single(x => x.Value == (int)parameter.Value!).Name;
                    displayValues.Add(name);
                }
                else
                {
                    displayValues.Add(parameter.Value!.ToString()!);
                }
            }

            return string.Join(", ", displayValues);
        }
    }
}