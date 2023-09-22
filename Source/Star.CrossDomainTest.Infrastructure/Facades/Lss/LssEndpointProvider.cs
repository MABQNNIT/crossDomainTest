namespace Star.CrossDomainTest.Infrastructure.Facades.Lss;

public class LssEndpointProvider : ILssEndpointProvider
{
    private readonly IContainerEnvironmentBuilder _containerEnvironmentBuilder;

    public LssEndpointProvider(IContainerEnvironmentBuilder containerEnvironmentBuilder)
    {
        _containerEnvironmentBuilder = containerEnvironmentBuilder;
    }

    public string GetEndpoint() => $"https://localhost:{_containerEnvironmentBuilder!.Lss!.GetMappedPublicPort(443)}";
}