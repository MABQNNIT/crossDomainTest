namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record EksterneDataEnvironment(string ImageVersion, WebApiContainer? WebApi, DatabaseContext? Database, DatabaseContext? StagingDatabase, BuildBatchJobContainerDelegate? EventPublisherBatchJob) : IBusinessDomainEnvironment, IWebApi, IDatabase
{
    public IEnumerable<EventReceiverContainer?> GetEventReceiverContainers()
    {
        yield break;
    }

    public string ToDockerHttpEndpoint(string name) => new($"http://{name}/");

    public IWebApi GetWebApi() => this;
}