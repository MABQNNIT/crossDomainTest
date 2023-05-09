using DotNet.Testcontainers.Containers;
using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

[DebuggerDisplay("{Container.Name}")]
public class ContainerDefinition
{
    public ContainerDefinition(IContainer container, Func<IContainer, Task>? onCreated = null)
    {
        Container = container;
        OnCreated = onCreated;
    }

    public IContainer Container { get; }
    public Func<IContainer, Task>? OnCreated { get; }

    public async Task<ContainerExecutionResult> Execute()
    {
        await Container.StartAsync();
        long exitCode = await Container.GetExitCodeAsync();
        var logs = await Container.GetLogsAsync();
        await Container.StopAsync();
        await Container.DisposeAsync();

        return new ContainerExecutionResult(exitCode, logs.Stdout);
    }
}
