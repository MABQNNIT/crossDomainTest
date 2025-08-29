using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class JoboenskeFacades
    {
        public JoboenskeFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new JoboenskeV1Facade(testPerson, securityContext, serviceProvider);
            V2 = new JoboenskeV2Facade(testPerson, securityContext, serviceProvider);
        }

        public JoboenskeV1Facade V1 { get; }
        public JoboenskeV2Facade V2 { get; }
    }
}
