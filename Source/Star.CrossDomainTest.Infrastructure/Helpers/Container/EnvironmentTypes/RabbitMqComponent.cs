namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record RabbitMqComponent(string Name, int ServerPort, int ManagementPort);