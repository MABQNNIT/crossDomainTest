using Microsoft.Extensions.Configuration;
using Star.Foundation.Framework.Configuration;

namespace Star.CrossDomainTest.Infrastructure.Facades;

public abstract class EndpointProviderBase
{
    protected abstract string ApplicationName { get; }
    private static readonly IConfigurationRoot Configuration = ConfigurationHelper.GetStarConfigurationRoot();

    //public string GetEndpoint() => $"https://{EndpointSuffix}.star.localhost/";
    public string GetEndpoint()
    {
        string key = $"Network__{ApplicationName}__ExternalUrl";
        string externalEnvironmentUrl = Configuration.GetSection("Network").GetSection(ApplicationName).GetValue<string>("ExternalUrl") ?? throw new ApplicationException(key);
        return externalEnvironmentUrl;
    }
}