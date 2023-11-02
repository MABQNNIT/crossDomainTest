namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet;

public class JobnetEndpointProvider : IJobnetEndpointProvider
{
    private readonly IContainerEnvironment _environment;

    public JobnetEndpointProvider(IContainerEnvironment environment)
    {
        _environment = environment;
    }
    public string GetEndpoint() => $"https://localhost:{_environment!.Lss!.GetMappedPublicPort(443)}";
}