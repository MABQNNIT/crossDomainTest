namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes
{
    public record MatchEnvironment(string ImageVersion, WebApiContainer? WebApi, DatabaseContext? Database) : IBusinessDomainEnvironment, IWebApi, IDatabase
    {
        public IEnumerable<EventReceiverContainer?> GetEventReceiverContainers()
        {
            yield break;
        }

        public IWebApi GetWebApi() => this;
    }
}