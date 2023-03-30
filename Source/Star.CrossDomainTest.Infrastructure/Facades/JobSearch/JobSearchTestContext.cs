using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.Framework.Security;
using System;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch
{
    public class JobSearchTestContext : TestContextBase<JobSearchImpersonatedTestContext, JobSearchBatchJobFacade>
    {
        public JobSearchTestContext(ITestPerson testPerson, JobSearchBatchJobFacade batchJobFacade, IServiceProvider serviceProvider) : base(testPerson, StarApplication.JobSearch, batchJobFacade, serviceProvider)
        {
        }

        protected override JobSearchImpersonatedTestContext Create(ITestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            return new JobSearchImpersonatedTestContext(new JobSearchFacades(testPerson, securityContext, serviceProvider));
        }

        protected override string GetConnectionString() => Constants.GetJobSearchUserConnectionString(true);
    }
}