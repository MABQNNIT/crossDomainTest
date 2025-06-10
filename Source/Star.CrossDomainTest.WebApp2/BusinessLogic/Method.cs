using Star.CrossDomainTest.WebApp2.DomainModel;
using System.Diagnostics;

namespace Star.CrossDomainTest.WebApp2.BusinessLogic
{
    [DebuggerDisplay("{Name}")]
    public record Method(string Name, string FullName, string Description, IEnumerable<Parameter> Parameters)
    {
        public string Id => FullName.Hash();
    }
}
