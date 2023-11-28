using System.Diagnostics;

namespace Star.CrossDomainTest.CodeGenerator.Domain
{
    [DebuggerDisplay("{Name}, {Type}")]
    public record Argument(string Name, Type Type);
}