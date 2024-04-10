namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record MedlemskabstilknytningEnvironment(string ImageVersion, WebApiContainer? WebApi, EventReceiverContainer? BorgerKommunikationEventReceiver, DatabaseContext? Database) : IWebApi, IDatabase, IBusinessDomainEnvironment
{
    //public string ToDockerHttpsEndpoint(string name) => new($"https://{name}");
    //public string ToDockerHttpsWebServiceUserEndpoint(string name) => new($"https://{name}/WebServiceUser");
    public IEnumerable<EventReceiverContainer?> GetEventReceiverContainers()
    {
        yield return BorgerKommunikationEventReceiver;
    }

    public IWebApi GetWebApi() => this;
}