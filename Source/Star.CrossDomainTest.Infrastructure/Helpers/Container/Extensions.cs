using System;
using System.Collections.Generic;
using System.IO;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Configurations;
using DotNet.Testcontainers.Containers;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public static class Extensions
{
    public static ContainerBuilder<T, T2, T3> WithEnvironmentIfValueNotNull<T, T2, T3>(this ContainerBuilder<T, T2, T3> builder, string name, string? value)
        where T : ContainerBuilder<T, T2, T3>
        where T2 : IContainer
        where T3 : IContainerConfiguration
    {
        return value is null ? builder : builder.WithEnvironment(name, value);
    }

    public static ContainerBuilder<T, T2, T3> WithBindMounts<T, T2, T3>(this ContainerBuilder<T, T2, T3> builder, IEnumerable<string> responseFiles)
        where T : ContainerBuilder<T, T2, T3>
        where T2 : IContainer
        where T3 : IContainerConfiguration
    {
        foreach (var responseFile in responseFiles)
        {
            builder = builder.WithBindMount(responseFile, $"/home/wiremock/__files/{Path.GetFileName(responseFile)}", AccessMode.ReadWrite);
        }
        return builder;
    }

    public static ContainerBuilder<T, T2, T3> AddEventBrokerPublisherConfiguration<T, T2, T3>(this ContainerBuilder<T, T2, T3> container, Func<string, string> containerNameFunc)
        where T : ContainerBuilder<T, T2, T3>
        where T2 : IContainer
        where T3 : IContainerConfiguration
    {
        return container.AddEventBrokerConfiguration(containerNameFunc, Constants.RabbitMqPublisherUser, Constants.RabbitMqPublisherPassword);
    }

    public static ContainerBuilder<T, T2, T3> AddEventBrokerSubscriberConfiguration<T, T2, T3>(this ContainerBuilder<T, T2, T3> container, Func<string, string> containerNameFunc)
        where T : ContainerBuilder<T, T2, T3>
        where T2 : IContainer
        where T3 : IContainerConfiguration
    {
        return container.AddEventBrokerConfiguration(containerNameFunc, Constants.RabbitMqSubscriberUser, Constants.RabbitMqSubscriberPassword);
    }

    private static ContainerBuilder<T, T2, T3> AddEventBrokerConfiguration<T, T2, T3>(this ContainerBuilder<T, T2, T3> container, Func<string, string> containerNameFunc, string user, string pass)
            where T : ContainerBuilder<T, T2, T3>
            where T2 : IContainer
            where T3 : IContainerConfiguration
    {
        return container
            .WithEnvironment("RabbitMq__HostName", containerNameFunc("myrabbitMq.star.localhost"))
            .WithEnvironment("RabbitMq__UserName", user)
            .WithEnvironment("RabbitMq__Password", pass)
            .WithEnvironment("RabbitMq__VirtualHost", "/")
            .WithEnvironment("RabbitMq__ConcurrentMessageLimit", "1")
            .WithEnvironment("RabbitMq__PrefetchCount", "1");
    }

    public static ContainerBuilder<T, T2, T3> AddLogConfiguration<T, T2, T3>(this ContainerBuilder<T, T2, T3> container, string servicename)
       where T : ContainerBuilder<T, T2, T3>
       where T2 : IContainer
       where T3 : IContainerConfiguration
    {
        return container
            .WithEnvironment("LOG_FILE_PATH", $"starlogs/{servicename}.log")
            .WithEnvironment("LOG_ENVIRONMENT_NAME", "Development")
            .WithEnvironment("LOG_MINIMUM_LEVEL", "Debug")
            .WithEnvironment("LOG_SILENT_FAIL", "false");
    }
}