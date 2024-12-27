namespace Star.CrossDomainTest.Infrastructure.Facades;

public abstract class EndpointProviderBase
{
    protected abstract string EndpointSuffix { get; }

    public string GetEndpoint() => $"https://apigateway.star.localhost/api/{EndpointSuffix}/";
}