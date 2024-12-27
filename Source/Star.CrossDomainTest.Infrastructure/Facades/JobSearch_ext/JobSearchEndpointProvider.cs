namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch_ext;

public class JobSearchEndpointProvider : EndpointProviderBase, IJobSearchEndpointProvider
{
    private readonly IContainerEnvironment _environment;

    public JobSearchEndpointProvider(IContainerEnvironment environment)
    {
        _environment = environment;
    }

    protected override string EndpointSuffix => "jobsearch";
}