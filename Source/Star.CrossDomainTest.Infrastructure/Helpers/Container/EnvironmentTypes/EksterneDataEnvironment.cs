namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record EksterneDataEnvironment(string ImageVersion, WebApiContainer? WebApi, DatabaseContext? Database, DatabaseContext? StagingDatabase, IContainer? EventPublisherBatchJob) : IBusinessDomainEnvironment, IWebApi
{
    public IEnumerable<EventReceiverContainer?> GetEventReceiverContainers()
    {
        yield break;
    }

    public IWebApi GetWebApi() => this;
}