using System;
using DotNet.Testcontainers.Builders;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public static class Extensions
{
    public static ContainerBuilder WithEnvironmentIfValueNotNull(this ContainerBuilder builder, string name, string? value) 
    {
        return value is null ? builder : builder.WithEnvironment(name, value);
    }

    public static ContainerBuilder AddEventBrokerConfiguration(this ContainerBuilder container, Func<string, string> containerNameFunc)
    {
        return container
            .WithEnvironment("RabbitMq__HostName", containerNameFunc("myrabbitMq.star.localhost"))
            .WithEnvironment("RabbitMq__UserName", "guest")
            .WithEnvironment("RabbitMq__Password", "guest")
            .WithEnvironment("RabbitMq__VirtualHost", "/");
    }
}