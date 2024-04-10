namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record TaxonomyEnvironment(string ImageVersion, WebApiContainer? WebApi, DatabaseContext? Database) : IBusinessDomainEnvironment, IWebApi, IDatabase
{
    public IEnumerable<EventReceiverContainer?> GetEventReceiverContainers()
    {
        yield break;
    }

    public string ToDockerHttpEndpoint(string name) => new($"http://{name}/");
    public IWebApi GetWebApi() => this;
}