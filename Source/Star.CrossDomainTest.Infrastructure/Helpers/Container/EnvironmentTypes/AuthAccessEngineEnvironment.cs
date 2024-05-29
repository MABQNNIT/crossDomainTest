namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record AuthAccessEngineEnvironment(string ImageVersion, WebApiContainer? WebApi, DatabaseContext? Database, EventReceiverContainer? EksternKommEventReceiver) : IWebApi, IDatabase, IBusinessDomainEnvironment
{
    public static string ToDockerHttpWebServiceUserEndpoint(string name) => new($"http://{name}/WebServiceUser");
    
    public IEnumerable<EventReceiverContainer?> GetEventReceiverContainers()
    {
        yield return EksternKommEventReceiver;
    }
    
    public IWebApi GetWebApi() => this;
}