namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;


public record EksternKommunikationEnvironment(string ImageVersion, WebApiContainer? WebApi, DatabaseContext? Database, EventReceiverContainer? Foundation, EventReceiverContainer? BorgerkommunikationEventReceiver, EventReceiverContainer? VisiteringOgStatusEventReceiver, EventReceiverContainer? EksterneDataEventReceiver, EventReceiverContainer? DfdgEventReceiver, IContainer QueuedMessageDispatchService) : IBusinessDomainEnvironment, IWebApi, IDatabase
{
    public IEnumerable<EventReceiverContainer?> GetEventReceiverContainers()
    {
        yield return Foundation;
        yield return BorgerkommunikationEventReceiver;
        yield return VisiteringOgStatusEventReceiver;
        yield return EksterneDataEventReceiver;
        yield return DfdgEventReceiver;
    }

    public IWebApi GetWebApi() => this;
}