namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record TaxonomyEnvironment(string ImageVersion, WebApiContainer? WebApi, DatabaseContext? Database) : IBusinessDomainEnvironment, IWebApi, IDatabase
{
    public IEnumerable<EventReceiverContainer?> GetEventReceiverContainers()
    {
        yield break;
    }

    public static string ToDockerHttpsEndpoint(string name) => new($"https://{name}:443/");
    public static string BaseName() => new("taxonomy-webapi");
    public IWebApi GetWebApi() => this;
}