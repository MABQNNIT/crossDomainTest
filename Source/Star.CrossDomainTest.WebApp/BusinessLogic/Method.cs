using Star.CrossDomainTest.WebApp.DomainModel;
using System.Diagnostics;

namespace Star.CrossDomainTest.WebApp.BusinessLogic
{
    [DebuggerDisplay("{Name}")]
    public record Method(string Name, string FullName, string Description, IEnumerable<Parameter> Parameters, IEnumerable<Method> SubMethods)
    {
        public string Id => FullName.Hash();
    }
}
