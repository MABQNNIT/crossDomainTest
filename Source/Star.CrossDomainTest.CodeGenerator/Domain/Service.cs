using System.Diagnostics;

namespace Star.CrossDomainTest.CodeGenerator.Domain
{
    [DebuggerDisplay("{Name}, {Version}")]
    public record Service(string Name, int Version, IEnumerable<Operation> Operations)
    {
        public IEnumerable<Type> ReferencedCodeListTypes => Operations.SelectMany(x => x.ReferencedCodeListTypes).Distinct().ToList();
    }
}