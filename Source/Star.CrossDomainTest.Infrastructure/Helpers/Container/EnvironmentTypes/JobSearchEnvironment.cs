namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record JobSearchEnvironment(DockerComponentWithPort? WebApi, DockerDatabaseComponent? Database, EventConsumerDockerComponent? EventReceiver);