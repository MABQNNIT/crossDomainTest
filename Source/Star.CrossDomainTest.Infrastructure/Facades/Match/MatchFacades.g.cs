using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.Match
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class MatchFacades : IFacades
    {
        public MatchFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            CodeLists = new CodeListsFacades(testPerson, securityContext, serviceProvider);
            JobannonceKlassificering = new JobannonceKlassificeringFacades(testPerson, securityContext, serviceProvider);
        }

        public CodeListsFacades CodeLists { get; }
        public JobannonceKlassificeringFacades JobannonceKlassificering { get; }
    }
}
