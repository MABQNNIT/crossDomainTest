namespace Star.CrossDomainTest.Infrastructure.Facades;

public abstract class EndpointProviderBase
{
    protected abstract string EndpointSuffix { get; }

    public string GetEndpoint() => $"https://{EndpointSuffix}.star.localhost/";
}