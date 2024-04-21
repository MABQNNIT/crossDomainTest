namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes
{
    public record BorgerindsatsEnvironment(string ImageVersion, WebApiContainer? WebApi, DatabaseContext? Database, EventReceiverContainer? EventReceiverBorgerkomm, EventReceiverContainer? EventReceiverVisiteringOgStatus, EventReceiverContainer? EventReceiverEksterneData, EventReceiverContainer? EventReceiverKontaktforloeb) : IBusinessDomainEnvironment, IWebApi, IDatabase
    {
        public IEnumerable<EventReceiverContainer?> GetEventReceiverContainers()
        {
            yield return EventReceiverBorgerkomm;
            yield return EventReceiverVisiteringOgStatus;
            yield return EventReceiverEksterneData;
            yield return EventReceiverKontaktforloeb;
        }

        public IWebApi GetWebApi() => this;
    }
}