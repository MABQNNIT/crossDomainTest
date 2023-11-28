using System.Diagnostics;

namespace Star.CrossDomainTest.CodeGenerator.Domain
{
    [DebuggerDisplay("{RelativePath}")]
    public record GeneratedCode(string RelativePath, string Code);
}
