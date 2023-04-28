using System.Diagnostics;

namespace Star.CrossDomainTest.CodeGenerator.Domain
{
    [DebuggerDisplay("{Name}, {Version}")]
    public class Service
    {
        public Service(string name, int version, IEnumerable<Operation> operations)
        {
            Name = name;
            Version = version;
            Operations = operations;
        }

        public string Name { get; }
        public int Version { get; }
        public IEnumerable<Operation> Operations { get; }
    }
}