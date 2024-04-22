namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record AuthAccessEngineEnvironment(string ImageVersion, WebApiContainer? WebApi, DatabaseContext? Database, EventReceiverContainer? EksternKommEventReceiver) : IWebApi, IDatabase, IBusinessDomainEnvironment
{
    //public string ToDockerHttpsEndpoint(string name) => new($"https://{name}");
    public string ToDockerHttpsWebServiceUserEndpoint(string name) => new($"https://{name}/WebServiceUser");
    public IEnumerable<EventReceiverContainer?> GetEventReceiverContainers()
    {
        yield return EksternKommEventReceiver;
    }
    public IWebApi GetWebApi() => this;
}