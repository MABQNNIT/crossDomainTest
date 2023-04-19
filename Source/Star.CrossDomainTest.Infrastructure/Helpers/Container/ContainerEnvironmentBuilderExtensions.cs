using DotNet.Testcontainers.Builders;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public static class ContainerEnvironmentBuilderExtensions
{
    public static ContainerBuilder AddEventBrokerConfiguration(this ContainerBuilder container)
    {
        return container.WithEnvironment("RabbitMq__HostName", "myrabbitMq.star.localhost")
            .WithEnvironment("RabbitMq__UserName", "guest")
            .WithEnvironment("RabbitMq__Password", "guest")
            .WithEnvironment("RabbitMq__VirtualHost", "/");
    }
}