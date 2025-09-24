using Star.Foundation.Framework.Security;
using System.Diagnostics;

namespace Star.CrossDomainTest.TestDataBuilder.BuilderInvocation
{
    [DebuggerDisplay("{MethodName}")]
    public class BuilderInstruction : ICloneable<BuilderInstruction>
    {
        public required StarApplication? Application { get; init; }

        public required string MethodName { get; init; }
        public required string MethodId { get; init; }

        public required IEnumerable<Parameter> Parameters { get; init; }


        public BuilderInstruction Clone()
        {
            throw new NotImplementedException();
        }
    }
}