using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.VisiteringOgStatus
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class VisiteringOgStatusFacades : IFacades
    {
        public VisiteringOgStatusFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            Aktivitetstillaeg = new AktivitetstillaegFacades(testPerson, securityContext, serviceProvider);
            CodeLists = new CodeListsFacades(testPerson, securityContext, serviceProvider);
            Employment = new EmploymentFacades(testPerson, securityContext, serviceProvider);
            Helbredsbegraensning = new HelbredsbegraensningFacades(testPerson, securityContext, serviceProvider);
            PersonVisitering = new PersonVisiteringFacades(testPerson, securityContext, serviceProvider);
            PersonVisiteringService = new PersonVisiteringServiceFacades(testPerson, securityContext, serviceProvider);
            Sanktion = new SanktionFacades(testPerson, securityContext, serviceProvider);
            Underretning = new UnderretningFacades(testPerson, securityContext, serviceProvider);
            VisiteringOgStatusStatus = new VisiteringOgStatusStatusFacades(testPerson, securityContext, serviceProvider);
        }

        public AktivitetstillaegFacades Aktivitetstillaeg { get; }
        public CodeListsFacades CodeLists { get; }
        public EmploymentFacades Employment { get; }
        public HelbredsbegraensningFacades Helbredsbegraensning { get; }
        public PersonVisiteringFacades PersonVisitering { get; }
        public PersonVisiteringServiceFacades PersonVisiteringService { get; }
        public SanktionFacades Sanktion { get; }
        public UnderretningFacades Underretning { get; }
        public VisiteringOgStatusStatusFacades VisiteringOgStatusStatus { get; }
    }
}
