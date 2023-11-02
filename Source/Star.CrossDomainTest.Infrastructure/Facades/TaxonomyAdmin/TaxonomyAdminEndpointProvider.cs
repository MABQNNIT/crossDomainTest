namespace Star.CrossDomainTest.Infrastructure.Facades.TaxonomyAdmin;

public class TaxonomyAdminEndpointProvider : ITaxonomyAdminEndpointProvider
{
    private readonly IContainerEnvironment _environment;

    public TaxonomyAdminEndpointProvider(IContainerEnvironment environment)
    {
        _environment = environment;
    }

    public string GetEndpoint() => $"https://localhost:{_environment!.TaxonomyAdmin.Ui!.GetMappedPublicPort(443)}";
}