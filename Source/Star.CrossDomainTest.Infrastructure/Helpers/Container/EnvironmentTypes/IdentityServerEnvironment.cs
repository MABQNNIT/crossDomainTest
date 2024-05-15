namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record IdentityServerEnvironment(string ImageVersion, WebApiContainer? WebApi, DatabaseContext? Database) : IWebApi, IDatabase
{
    public string ToDockerHttpEndpoint(string name) => new($"http://{name}");

    public string ToDockerExternalHttpEndpoint(int port)
    {
        return $"http://star.localhost:{port}";
    }

    public string GetIssuer()
    {
        return "http://star.localhost";
    }
}