using System.Diagnostics;

namespace Star.CrossDomainTest.CodeGenerator.Domain
{
    [DebuggerDisplay("{Name}")]
    public record Operation(string Name, Type ReturnType, IEnumerable<Argument> Arguments, IEnumerable<Type> ReferencedCodeListTypes);
}