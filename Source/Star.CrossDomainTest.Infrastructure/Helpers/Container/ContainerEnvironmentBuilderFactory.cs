namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public static class ContainerEnvironmentBuilderFactory
{
    public static IContainerEnvironmentBuilderStep Create()
    {
        return new ContainerEnvironmentBuilder();
    }
}