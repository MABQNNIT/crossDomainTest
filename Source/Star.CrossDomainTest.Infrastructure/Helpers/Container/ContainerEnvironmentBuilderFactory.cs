namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public static class ContainerEnvironmentBuilderFactory
{
    public static IContainerEnvironmentBuilder Create()
    {
        return new ContainerEnvironmentBuilder();
    }

    public static IContainerEnvironmentBuilder Create(IContainerEnvironmentCustomizations customizations)
    {
        return new ContainerEnvironmentBuilder(customizations);
    }
}