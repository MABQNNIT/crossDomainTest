namespace Star.CrossDomainTest.Infrastructure.Facades.TaxonomyAdmin;

public class TaxonomyAdminEndpointProvider : ITaxonomyAdminEndpointProvider
{
    private readonly IContainerEnvironmentBuilder _containerEnvironmentBuilder;

    public TaxonomyAdminEndpointProvider(IContainerEnvironmentBuilder containerEnvironmentBuilder)
    {
        _containerEnvironmentBuilder = containerEnvironmentBuilder;
    }

    public string GetEndpoint() => $"https://localhost:{_containerEnvironmentBuilder!.TaxonomyAdmin.WebApp!.GetMappedPublicPort(443)}";
}