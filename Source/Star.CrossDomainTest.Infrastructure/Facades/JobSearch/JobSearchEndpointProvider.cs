using Star.CrossDomainTest.Infrastructure.Helpers.Container;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch;

public class JobSearchEndpointProvider : IJobSearchEndpointProvider
{
    private readonly IContainerEnvironmentBuilder _containerEnvironmentBuilder;

    public JobSearchEndpointProvider(IContainerEnvironmentBuilder containerEnvironmentBuilder)
    {
        _containerEnvironmentBuilder = containerEnvironmentBuilder;
    }
    public string GetEndpoint() => $"https://localhost:{_containerEnvironmentBuilder!.JobSearch!.WebApi!.GetMappedPublicPort(443)}/";
}