namespace Star.CrossDomainTest.Infrastructure.Facades.Lss_ext;

public class LssEndpointProvider : ILssEndpointProvider
{
    private readonly IContainerEnvironment _environment;

    public LssEndpointProvider(IContainerEnvironment environment)
    {
        _environment = environment;
    }

    public string GetEndpoint() => $"https://localhost:{_environment!.Lss.WebApp!.GetMappedPublicPort(443)}";
}