using DotNet.Testcontainers.Builders;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public static class ContainerEnvironmentBuilderExtensions
{
    public static ContainerBuilder AddEventBrokerConfiguration(this ContainerBuilder container)
    {
        return container.WithEnvironment("RabbitMq__HostName", "myrabbitMq")
            .WithEnvironment("RabbitMq__UserName", "guest")
            .WithEnvironment("RabbitMq__Password", "guest")
            .WithEnvironment("RabbitMq__VirtualHost", "/");
    }

    public static ContainerBuilder WithImageAndName(this ContainerBuilder container, string imageNameAndName)
    {
        return container.WithName(imageNameAndName)
            .WithImage(imageNameAndName)
            .WithCleanUp(true);
    }
}