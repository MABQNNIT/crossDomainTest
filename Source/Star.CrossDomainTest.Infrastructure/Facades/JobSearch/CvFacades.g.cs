using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class CvFacades
    {
        public CvFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V2 = new CvV2Facade(testPerson, securityContext, serviceProvider);
            V3 = new CvV3Facade(testPerson, securityContext, serviceProvider);
        }

        public CvV2Facade V2 { get; }
        public CvV3Facade V3 { get; }
    }
}
