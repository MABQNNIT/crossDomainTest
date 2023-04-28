using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class CvSoegeServiceFacades
    {
        public CvSoegeServiceFacades(ITestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new CvSoegeServiceV1Facade(testPerson, securityContext, serviceProvider);
        }

        public CvSoegeServiceV1Facade V1 { get; }
    }
}
