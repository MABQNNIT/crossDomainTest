#nullable disable
using Star.CrossDomainTest.Infrastructure.Helpers.Container;

namespace Star.CrossDomainTest.Infrastructure.Facades.Taxonomy;

public class TaxonomyEndpointProvider : ITaxonomyEndpointProvider
{
    private readonly IContainerEnvironmentBuilder _containerEnvironmentBuilder;

    public TaxonomyEndpointProvider(IContainerEnvironmentBuilder containerEnvironmentBuilder)
    {
        _containerEnvironmentBuilder = containerEnvironmentBuilder;
    }
    public string GetEndpoint() => $"https://localhost:{_containerEnvironmentBuilder!.ApiGateway!.GetMappedPublicPort(443)}/api/taxonomy/";
}