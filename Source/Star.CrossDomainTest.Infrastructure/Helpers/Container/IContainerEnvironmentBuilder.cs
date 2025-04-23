namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public interface IContainerEnvironmentBuilder
{
    Task<IContainerEnvironment> StartEnvironment(Func<IContainerEnvironment, Task> onAfterDatabaseStartup);
    ContainerEnvironmentBuilderContext Context { get; }
    ActiveEnvironments ActiveEnvironments { get; }
}