namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record EksterneDataEnvironment(DockerComponentWithPort? WebApi, DockerDatabaseComponent? Database, BatchJobDockerComponent? EventPublisherBatchJob);