using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksterneData
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class EksterneDataFacades : IFacades
    {
        public EksterneDataFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            CodeLists = new CodeListsFacades(testPerson, securityContext, serviceProvider);
            Employment = new EmploymentFacades(testPerson, securityContext, serviceProvider);
            Jobcenter = new JobcenterFacades(testPerson, securityContext, serviceProvider);
            PersonStatus = new PersonStatusFacades(testPerson, securityContext, serviceProvider);
            SUOplysninger = new SUOplysningerFacades(testPerson, securityContext, serviceProvider);
            Uddannelsesinstitution = new UddannelsesinstitutionFacades(testPerson, securityContext, serviceProvider);
        }

        public CodeListsFacades CodeLists { get; }
        public EmploymentFacades Employment { get; }
        public JobcenterFacades Jobcenter { get; }
        public PersonStatusFacades PersonStatus { get; }
        public SUOplysningerFacades SUOplysninger { get; }
        public UddannelsesinstitutionFacades Uddannelsesinstitution { get; }
    }
}
