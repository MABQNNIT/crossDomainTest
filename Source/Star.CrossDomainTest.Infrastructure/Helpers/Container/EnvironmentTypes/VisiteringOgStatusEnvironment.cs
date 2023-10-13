namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes
{
    public record VisiteringOgStatusEnvironment(string ImageVersion, WebApiContainer? WebApi, DatabaseContext? Database, EventReceiverContainer? EventReceiverDFDG, EventReceiverContainer? EventReceiverBorgerkomm, EventReceiverContainer? EventReceiverEksterneData) : IEnvironment
    {
        public IEnumerable<EventReceiverContainer?> GetEventReceiverContainers()
        {
            yield return EventReceiverDFDG;
            yield return EventReceiverBorgerkomm;
            yield return EventReceiverEksterneData;
        }

        public WebApiContainer? GetWebApi() => WebApi;
    }
}