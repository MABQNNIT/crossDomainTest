using System.Diagnostics;

namespace Star.CrossDomainTest.CodeGenerator.Domain
{
    [DebuggerDisplay("{Name}")]
    public class Operation
    {
        public Operation(string name, Type returnType, IEnumerable<Argument> arguments)
        {
            Name = name;
            ReturnType = returnType;
            Arguments = arguments;
        }

        public string Name { get; }
        public Type ReturnType { get; }
        public IEnumerable<Argument> Arguments { get; }
    }
}