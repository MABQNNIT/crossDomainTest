using Star.CrossDomainTest.WebApp.Shared;
using System.Diagnostics;

namespace Star.CrossDomainTest.WebApp.Server.BusinessLogic
{
    [DebuggerDisplay("{Name}")]
    public class Method
    {
        public Method(string name, string fullName, IEnumerable<Parameter> parameters)
        {
            Name = name;
            FullName = fullName;
            Parameters = parameters;
        }

        public string Name { get; }
        public string FullName { get; }
        public IEnumerable<Parameter> Parameters { get; }
        public string Id => FullName.Hash();
    }
}
