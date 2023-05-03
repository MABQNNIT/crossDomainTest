using DotNet.Testcontainers.Builders;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public static class Extensions
{
    public static ContainerBuilder WithEnvironmentIfValueNotNull(this ContainerBuilder builder, string name, string? value) 
    {
        return value is null ? builder : builder.WithEnvironment(name, value);
    }

    public static ContainerBuilder WithUniqueName(this ContainerBuilder builder, string name)
    {
        return builder.WithName(ContainerEnvironmentBuilder.GetRandomSuffix() + "-" + name);
    }
}