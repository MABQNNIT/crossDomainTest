using Star.Foundation.Framework.Security;
using System.Diagnostics;

namespace Star.CrossDomainTest.Common.BuilderInvocation
{
    [DebuggerDisplay("{Application} {MethodName}")]
    public class BuilderInstruction : ICloneable<BuilderInstruction>
    {
        public required StarApplication? Application { get; init; }

        public required string MethodName { get; init; }
        public required string MethodId { get; init; }

        public required IEnumerable<ParameterValue> Parameters { get; init; }

        public BuilderInstruction Clone()
        {
            return new BuilderInstruction
            {
                Application = Application,
                MethodName = MethodName,
                MethodId = MethodId,
                Parameters = Parameters.Select(p => p.Clone()).ToList()
            };
        }
    }
}