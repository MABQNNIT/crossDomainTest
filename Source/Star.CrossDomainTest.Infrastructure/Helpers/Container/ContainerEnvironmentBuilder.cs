using Star.CrossDomainTest.Infrastructure.Helpers.Container.Helpers;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

internal class ContainerEnvironmentBuilder : IContainerEnvironmentBuilder
{
    public ContainerEnvironmentBuilderContext Context { get; }
    public ActiveEnvironments ActiveEnvironments { get; } = new();

    internal ContainerEnvironmentBuilder()
    {
        Context = new ContainerEnvironmentBuilderContext();

        StarLogger.Instance.MinLogLevel = LogLevel.Warning;
    }

    public async Task<IContainerEnvironment> StartEnvironment(Func<IContainerEnvironment, Task> onAfterDatabaseStartup)
    {
        await onAfterDatabaseStartup(Context.ContainerEnvironment);
        Context.ContainerEnvironment.ActiveEnvironments = this.ActiveEnvironments;
        return Context.ContainerEnvironment;
    }
}


public record DatabaseContext(string ConnectionName)
{
    public DatabaseContext(StarApplication starApplication) : this(starApplication.ToString())
    {
    }
}