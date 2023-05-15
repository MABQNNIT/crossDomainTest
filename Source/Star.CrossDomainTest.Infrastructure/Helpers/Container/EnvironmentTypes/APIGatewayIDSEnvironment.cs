using DotNet.Testcontainers.Containers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.SqlServer;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.WebApi;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record IdentityServerEnvironment(string ImageVersion, IContainer? IDS, MsSqlContainer? Database)
{
    public string ToDockerHttpsEndpoint() => new($"https://{IDS.Name}:443/");
    public string ToDockerHttpsAuthEndpoint() => new($"https://{IDS.Name}:443/auth/");
}