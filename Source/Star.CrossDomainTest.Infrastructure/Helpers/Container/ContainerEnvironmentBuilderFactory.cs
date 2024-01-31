namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public static class ContainerEnvironmentBuilderFactory
{
    public static IContainerEnvironmentBuilder Create()
    {
        return new ContainerEnvironmentBuilder()
            .WithDatamonitorDb(); //all tests should have the data monitor in place. This component will verify data integrity
    }
}