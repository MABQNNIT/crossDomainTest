using Star.CrossDomainTest.WebApp.Helpers;
using System.Diagnostics;

namespace Star.CrossDomainTest.WebApp.DomainModel
{
    [DebuggerDisplay("{Name}")]
    public record BuilderMethod(string Name, string FullName, string Description, IEnumerable<Parameter> Parameters, IEnumerable<BuilderMethod> SubMethods)
    {
        public string Id => FullName.Hash();
    }
}
