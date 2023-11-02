namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record EksterneDataEnvironment(string ImageVersion, WebApiContainer? WebApi, DatabaseContext? Database, DatabaseContext? StagingDatabase, OnBuildBatchJobContainer? EventPublisherBatchJob) : IBusinessDomainEnvironment, IWebApi, IDatabase
{
    public IEnumerable<EventReceiverContainer?> GetEventReceiverContainers()
    {
        yield break;
    }

    public IWebApi GetWebApi() => this;
}