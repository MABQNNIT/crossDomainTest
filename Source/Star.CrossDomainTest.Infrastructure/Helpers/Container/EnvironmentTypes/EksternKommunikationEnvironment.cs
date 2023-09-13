namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;


public record EksternKommunikationEnvironment(string ImageVersion, WebApiContainer? WebApi, DatabaseContext? Database, EventReceiverContainer? Foundation, EventReceiverContainer? BorgerkommunikationEventReceiver, EventReceiverContainer? VisiteringOgStatusEventReceiver, EventReceiverContainer? EksterneDataEventReceiver, IContainer QueuedMessageDispatchService) : IEnvironment
{
    public IEnumerable<EventReceiverContainer?> GetEventReceiverContainers()
    {
        yield return Foundation;
        yield return BorgerkommunikationEventReceiver;
        yield return VisiteringOgStatusEventReceiver;
        yield return EksterneDataEventReceiver;
    }

    public WebApiContainer? GetWebApi() => WebApi;
}