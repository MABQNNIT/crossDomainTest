using DotNet.Testcontainers.Containers;
using Org.BouncyCastle.Crypto;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.SqlServer;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.WebApi;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record TaxonomyEnvironment(string ImageVersion, WebApiContainer? WebApi, MsSqlContainer? Database)
{
    public string ToDockerHttpsEndpoint(string name) => new($"https://{name}:443/");
    public string BaseName() => new("taxonomybackend.star.localhost");
}