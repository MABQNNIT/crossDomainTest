namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record IdentityServerEnvironment(string ImageVersion, WebApiContainer? WebApi, DatabaseContext? Database) : IWebApi, IDatabase
{
    public string ToDockerHttpsEndpoint(string name) => new($"https://{name}");

    public string ToDockerExternalHttpsEndpoint(int port) => $"https://star.localhost:{port}";

    public string BaseName() => new("identityserverbackend"); //TODO: refactor this: see Taxonomy.WebApi
}