using System.Diagnostics;

namespace Star.CrossDomainTest.CodeGenerator.Domain
{
    [DebuggerDisplay("{Name}, {Type}")]
    public class Argument
    {
        public Argument(string name, Type type)
        {
            Name = name;
            Type = type;
        }

        public string Name { get; }
        public Type Type { get; }
    }
}