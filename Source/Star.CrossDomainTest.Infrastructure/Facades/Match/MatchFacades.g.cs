using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.Match
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class MatchFacades : IFacades
    {
        public MatchFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            Automatch = new AutomatchFacades(testPerson, securityContext, serviceProvider);
            CodeLists = new CodeListsFacades(testPerson, securityContext, serviceProvider);
            Jobannonce = new JobannonceFacades(testPerson, securityContext, serviceProvider);
            JobannonceKlassificering = new JobannonceKlassificeringFacades(testPerson, securityContext, serviceProvider);
            PersonJobAd = new PersonJobAdFacades(testPerson, securityContext, serviceProvider);
            PersonJobAgent = new PersonJobAgentFacades(testPerson, securityContext, serviceProvider);
        }

        public AutomatchFacades Automatch { get; }
        public CodeListsFacades CodeLists { get; }
        public JobannonceFacades Jobannonce { get; }
        public JobannonceKlassificeringFacades JobannonceKlassificering { get; }
        public PersonJobAdFacades PersonJobAd { get; }
        public PersonJobAgentFacades PersonJobAgent { get; }
    }
}
