#nullable disable
using Star.CrossDomainTest.Infrastructure.Facades.Taxonomy;

namespace Star.CrossDomainTest.Infrastructure.Facades.Taxonomy_ext;

public class TaxonomyEndpointProvider : EndpointProviderBase, ITaxonomyEndpointProvider
{
    protected override string ApplicationName => "taxonomy";
}