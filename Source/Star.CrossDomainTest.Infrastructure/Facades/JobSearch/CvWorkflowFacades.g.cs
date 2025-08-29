using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class CvWorkflowFacades
    {
        public CvWorkflowFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new CvWorkflowV1Facade(testPerson, securityContext, serviceProvider);
            V2 = new CvWorkflowV2Facade(testPerson, securityContext, serviceProvider);
        }

        public CvWorkflowV1Facade V1 { get; }
        public CvWorkflowV2Facade V2 { get; }
    }
}
