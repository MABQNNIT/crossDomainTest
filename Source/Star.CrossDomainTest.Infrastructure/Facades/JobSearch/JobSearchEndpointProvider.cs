using Star.CrossDomainTest.Infrastructure.Helpers.Container;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch;

public class JobSearchEndpointProvider : IJobSearchEndpointProvider
{
    private readonly ContainerEnvironmentBuilder _containerEnvironmentBuilder;

    public JobSearchEndpointProvider(ContainerEnvironmentBuilder containerEnvironmentBuilder)
    {
        _containerEnvironmentBuilder = containerEnvironmentBuilder;
    }
    public string GetEndpoint() => $"https://localhost:{_containerEnvironmentBuilder!.JobSearch!.WebApi!.GetMappedPublicPort(443)}/";
}