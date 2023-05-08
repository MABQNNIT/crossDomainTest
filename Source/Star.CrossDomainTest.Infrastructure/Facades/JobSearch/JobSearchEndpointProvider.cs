using Star.CrossDomainTest.Infrastructure.Helpers.Container;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch;

public class JobSearchEndpointProvider : IJobSearchEndpointProvider
{
    private readonly ContainerEnvironmentBuilder _builder;

    public JobSearchEndpointProvider(ContainerEnvironmentBuilder builder)
    {
        _builder = builder;
    }

    public string GetEndpoint() => $"https://localhost:{_builder!.JobSearch!.WebApi!.ExternalPort}/";
}