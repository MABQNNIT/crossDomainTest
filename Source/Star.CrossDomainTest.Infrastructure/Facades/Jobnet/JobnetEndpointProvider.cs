namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet;

public class JobnetEndpointProvider : IJobnetEndpointProvider
{
    private readonly IContainerEnvironmentBuilder _containerEnvironmentBuilder;

    public JobnetEndpointProvider(IContainerEnvironmentBuilder containerEnvironmentBuilder)
    {
        _containerEnvironmentBuilder = containerEnvironmentBuilder;
    }
    public string GetEndpoint() => $"https://localhost:{_containerEnvironmentBuilder!.Lss!.GetMappedPublicPort(443)}";
}