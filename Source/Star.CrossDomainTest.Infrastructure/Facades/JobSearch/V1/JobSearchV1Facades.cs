using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.Framework.Security;
using System;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch.V1
{
    public class JobSearchV1Facades
    {
        public JobSearchV1Facades(ITestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            Joboenske = new JoboenskeV1Facade(testPerson, securityContext, serviceProvider);
            CodeLists = new CodeListsV1Facade(testPerson, securityContext, serviceProvider);
            CvSoege = new CvSoegeV1Facade(testPerson, securityContext, serviceProvider);
        }

        public JoboenskeV1Facade Joboenske { get; }
        public CodeListsV1Facade CodeLists { get; }
        public CvSoegeV1Facade CvSoege { get; }
    }
}