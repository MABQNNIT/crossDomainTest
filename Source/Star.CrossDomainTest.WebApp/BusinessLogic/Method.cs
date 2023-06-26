using Star.CrossDomainTest.WebApp.DomainModel;
using System.Diagnostics;

namespace Star.CrossDomainTest.WebApp.BusinessLogic
{
    [DebuggerDisplay("{Name}")]
    public class Method
    {
        public Method(string name, string fullName, string? description, IEnumerable<Parameter> parameters)
        {
            Name = name;
            FullName = fullName;
            Description = description;
            Parameters = parameters;
        }

        public string Name { get; }
        public string FullName { get; }
        public string? Description { get; }
        public IEnumerable<Parameter> Parameters { get; }
        public string Id => FullName.Hash();
    }
}
