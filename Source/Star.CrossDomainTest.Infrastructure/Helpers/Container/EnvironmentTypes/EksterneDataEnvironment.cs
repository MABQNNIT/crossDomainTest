namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record EksterneDataEnvironment(string ImageVersion, WebApiContainer? WebApi, DatabaseContext? Database, IContainer? EventPublisherBatchJob);