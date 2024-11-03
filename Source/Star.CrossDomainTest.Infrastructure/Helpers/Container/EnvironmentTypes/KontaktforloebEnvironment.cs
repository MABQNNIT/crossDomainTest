namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes
{
    public record KontaktforloebEnvironment(string ImageVersion, WebApiContainer? WebApi, DatabaseContext? Database, EventReceiverContainer? EventReceiverBorgerkomm, EventReceiverContainer? EventReceiverVisiteringOgStatus, EventReceiverContainer? EventReceiverEksterneData) : IBusinessDomainEnvironment, IWebApi, IDatabase
    {
        public IEnumerable<EventReceiverContainer?> GetEventReceiverContainers()
        {
            yield return EventReceiverBorgerkomm;
            yield return EventReceiverVisiteringOgStatus;
            yield return EventReceiverEksterneData;
        }

        public string ToDockerHttpEndpoint(string name) => new($"http://{name}/");

        public IWebApi GetWebApi() => this;
    }
}