namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record TaxonomyEnvironment(string ImageVersion, WebApiContainer? WebApi, DatabaseContext? Database) : IBusinessDomainEnvironment, IWebApi, IDatabase
{
    public IEnumerable<EventReceiverContainer?> GetEventReceiverContainers()
    {
        yield break;
    }

    public string ToDockerHttpsEndpoint(string name) => new($"https://{name}:443/");
    public string BaseName() => new("taxonomy-webapi");
    public IWebApi GetWebApi() => this;
}