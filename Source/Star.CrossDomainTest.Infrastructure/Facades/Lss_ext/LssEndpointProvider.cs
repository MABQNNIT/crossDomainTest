namespace Star.CrossDomainTest.Infrastructure.Facades.Lss_ext;

public class LssEndpointProvider : EndpointProviderBase, ILssEndpointProvider
{
    private readonly IContainerEnvironment _environment;

    public LssEndpointProvider(IContainerEnvironment environment)
    {
        _environment = environment;
    }

    protected override string ApplicationName => "lss";
}