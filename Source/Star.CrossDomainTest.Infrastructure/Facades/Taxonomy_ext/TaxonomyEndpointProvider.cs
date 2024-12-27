#nullable disable
using Star.CrossDomainTest.Infrastructure.Facades.Taxonomy;

namespace Star.CrossDomainTest.Infrastructure.Facades.Taxonomy_ext;

public class TaxonomyEndpointProvider : EndpointProviderBase, ITaxonomyEndpointProvider
{
    private readonly IContainerEnvironment _environment;

    public TaxonomyEndpointProvider(IContainerEnvironment environment)
    {
        _environment = environment;
    }

    protected override string EndpointSuffix => "taxonomy";
}