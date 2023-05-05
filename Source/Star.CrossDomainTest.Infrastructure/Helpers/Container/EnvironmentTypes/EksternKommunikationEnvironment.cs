namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record EksternKommunikationEnvironment(DockerComponentWithPort? WebApi, DockerDatabaseComponent? Database, DockerComponent? EventReceiver);