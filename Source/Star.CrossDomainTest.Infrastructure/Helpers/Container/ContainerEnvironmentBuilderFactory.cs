namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public static class ContainerEnvironmentBuilderFactory
{
    public static IContainerEnvironmentBuilderStep Create(bool includeInit = true)
    {
        return includeInit ? new ContainerEnvironmentBuilder().WithInit() : new ContainerEnvironmentBuilder();
    }
}