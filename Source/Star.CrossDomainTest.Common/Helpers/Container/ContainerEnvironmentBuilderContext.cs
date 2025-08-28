namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public class ContainerEnvironmentBuilderContext
{
    internal ContainerEnvironmentBuilderContext()
    {
    }

    internal IContainerEnvironment ContainerEnvironment { get; } = new ContainerEnvironment();

    internal string GetName(string containerName, bool addDomainSuffix)
    {
        return ((ContainerEnvironment)ContainerEnvironment).GetEnvironmentCode() + "-" + containerName +
                (addDomainSuffix ? ".star.localhost" : string.Empty);
    }

    internal string GetName(string containerName)
    {
        return GetName(containerName, true);
    }
}
