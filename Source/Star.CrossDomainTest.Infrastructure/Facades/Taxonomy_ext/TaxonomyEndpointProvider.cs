#nullable disable
using Star;
using Star.CrossDomainTest.Infrastructure.Facades.Taxonomy;

namespace Star.CrossDomainTest.Infrastructure.Facades.Taxonomy_ext;

public class TaxonomyEndpointProvider : ITaxonomyEndpointProvider
{
    private readonly IContainerEnvironment _environment;

    public TaxonomyEndpointProvider(IContainerEnvironment environment)
    {
        _environment = environment;
    }
    public string GetEndpoint() => $"https://localhost:{_environment!.ApiGateway!.WebApi!.GetMappedPublicPort(443)}/api/taxonomy/";
}