#nullable disable
namespace Star.CrossDomainTest.Infrastructure.Facades.Taxonomy;

public class TaxonomyEndpointProvider : ITaxonomyEndpointProvider
{
    private readonly IContainerEnvironment _environment;

    public TaxonomyEndpointProvider(IContainerEnvironment environment)
    {
        _environment = environment;
    }
    public string GetEndpoint() => $"https://localhost:{_environment!.ApiGateway!.WebApi!.GetMappedPublicPort(443)}/api/taxonomy/";
}