using DotNet.Testcontainers.Containers;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record RabbitMqComponent(/*int ServerPort, int ManagementPort, */IContainer Container);