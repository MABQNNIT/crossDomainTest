namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public class ContainerEnvironmentBuilderContext
{
    internal ContainerEnvironmentBuilderContext()
    {
    }

    internal ContainerEnvironment ContainerEnvironment { get; } = new();

    internal string GetName(string containerName, bool addDomainSuffix)
    {
        return ContainerEnvironment.GetEnvironmentCode() + "-" + containerName +
               (addDomainSuffix ? ".star.localhost" : string.Empty);
    }

    internal string GetName(string containerName)
    {
        return GetName(containerName, true);
    }
}
