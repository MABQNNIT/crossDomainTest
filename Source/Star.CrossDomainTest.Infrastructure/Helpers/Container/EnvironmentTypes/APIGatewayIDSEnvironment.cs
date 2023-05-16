using DotNet.Testcontainers.Containers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.SqlServer;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.WebApi;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record IdentityServerEnvironment(string ImageVersion, IContainer? IDS, MsSqlContainer? Database)
{
    public string ToDockerHttpsEndpoint(string name) => new($"https://{name}");
    public string ToDockerHttpsAuthEndpoint(string name) => new($"https://{name}/auth");
    public string BaseName() => new("identityserverbackend.star.localhost");
}