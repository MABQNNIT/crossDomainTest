using DotNet.Testcontainers.Containers;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record IdentityServerEnvironment(string ImageVersion, IContainer? WebApi, DatabaseContext? Database)
{
    public string ToDockerHttpsEndpoint(string name) => new($"https://{name}");
    public string ToDockerHttpsAuthEndpoint(string name) => new($"https://{name}/auth");
    public string BaseName() => new("identityserverbackend.star.localhost");
}