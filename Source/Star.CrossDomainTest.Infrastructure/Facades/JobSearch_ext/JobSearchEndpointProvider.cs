namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch_ext;

public class JobSearchEndpointProvider : IJobSearchEndpointProvider
{
    private readonly IContainerEnvironment _environment;

    public JobSearchEndpointProvider(IContainerEnvironment environment)
    {
        _environment = environment;
    }

    public string GetEndpoint() => $"https://localhost:{_environment!.ApiGateway!.WebApi!.GetMappedPublicPort(443)}/api/jobsearch/";
}