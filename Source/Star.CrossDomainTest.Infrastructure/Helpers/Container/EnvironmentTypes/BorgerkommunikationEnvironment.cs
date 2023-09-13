namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes
{
    public record BorgerkommunikationEnvironment(string ImageVersion, WebApiContainer? WebApi, DatabaseContext? Database, EventReceiverContainer? EventReceiverBorgerindsats, EventReceiverContainer? EventReceiverVisiteringOgStatus, EventReceiverContainer? EventReceiverEksterneData) : IEnvironment
    {
        public IEnumerable<EventReceiverContainer?> GetEventReceiverContainers()
        {
            yield return EventReceiverBorgerindsats;
            yield return EventReceiverVisiteringOgStatus;
            yield return EventReceiverEksterneData;
        }

        public WebApiContainer? GetWebApi() => WebApi;
    }
}