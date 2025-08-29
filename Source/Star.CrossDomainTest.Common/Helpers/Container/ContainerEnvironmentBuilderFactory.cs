namespace Star.CrossDomainTest.Common.Helpers.Container;

public static class ContainerEnvironmentBuilderFactory
{
    public static IContainerEnvironmentBuilder Create()
    {
        return new ContainerEnvironmentBuilder();
    }
}