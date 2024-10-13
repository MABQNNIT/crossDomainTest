namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record JobSearchEnvironment(string ImageVersion, WebApiContainer? WebApi, DatabaseContext? Database, EventReceiverContainer? BorgerIndsatsEventReceiver, EventReceiverContainer? BorgerKommunikationEventReceiver, EventReceiverContainer? TaxonomyEventReceiver, EventReceiverContainer? VisiteringOgStatusEventReceiver, BuildBatchJobContainerDelegate? BatchJobRunner) : IBusinessDomainEnvironment, IWebApi, IDatabase
{
    public IEnumerable<EventReceiverContainer?> GetEventReceiverContainers()
    {
        yield return BorgerIndsatsEventReceiver;
        yield return BorgerKommunikationEventReceiver;
        yield return TaxonomyEventReceiver;
        yield return VisiteringOgStatusEventReceiver;
    }

    public string ToDockerHttpEndpoint(string name) => new($"http://{name}/");

    public IWebApi GetWebApi() => this;
}
