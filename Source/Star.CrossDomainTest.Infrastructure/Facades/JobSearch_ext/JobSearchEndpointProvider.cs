namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch_ext;

public class JobSearchEndpointProvider : EndpointProviderBase, IJobSearchEndpointProvider
{
    protected override string ApplicationName => "jobsearch";
}