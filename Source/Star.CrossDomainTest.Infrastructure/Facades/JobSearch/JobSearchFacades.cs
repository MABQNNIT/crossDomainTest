using Star.CrossDomainTest.Infrastructure.Facades.JobSearch.V1;
using Star.CrossDomainTest.Infrastructure.Facades.JobSearch.V2;
using Star.CrossDomainTest.Infrastructure.Facades.JobSearch.V3;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.Framework.Security;
using System;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch
{
    public class JobSearchFacades : IFacades
    {
        public JobSearchFacades(ITestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new JobSearchV1Facades(testPerson, securityContext, serviceProvider);
            V2 = new JobSearchV2Facades(testPerson, securityContext, serviceProvider);
            V3 = new JobSearchV3Facades(testPerson, securityContext, serviceProvider);
        }

        public JobSearchV1Facades V1 { get; }
        public JobSearchV2Facades V2 { get; }
        public JobSearchV3Facades V3 { get; }
    }
}