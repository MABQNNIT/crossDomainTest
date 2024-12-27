using Star.CrossDomainTest.Infrastructure.Helpers.Container.Helpers;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

internal class ContainerEnvironmentBuilder : IContainerEnvironmentBuilder
{
    public ContainerEnvironmentBuilderContext Context { get; }
    public const string InitContainer = "init-container";

    internal ContainerEnvironmentBuilder()
    {
        Context = new ContainerEnvironmentBuilderContext();

        StarLogger.Instance.MinLogLevel = LogLevel.Warning;
    }

    public async Task<IContainerEnvironment> StartEnvironment(Func<IContainerEnvironment, Task> onAfterDatabaseStartup)
    {
        return Context.ContainerEnvironment;
    }
}


public record DatabaseContext(string DatabaseName, UsernamePasswordSet Credentials);