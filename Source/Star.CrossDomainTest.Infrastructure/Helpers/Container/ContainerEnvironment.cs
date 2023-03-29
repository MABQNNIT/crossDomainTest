using DotNet.Testcontainers.Networks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public class ContainerEnvironment : IDisposable
{
    private readonly ICollection<ContainerDefinition> _containers;
    private readonly INetwork _network;

    public ContainerEnvironment(ICollection<ContainerDefinition> containers, INetwork network)
    {
        _containers = containers;
        _network = network;
    }

    public void Dispose()
    {
        foreach (var container in _containers)
        {
            container.Container.StopAsync().GetAwaiter().GetResult();
        }

        _network.DeleteAsync().GetAwaiter().GetResult();
    }

    public async Task StartAll()
    {
        await _network.CreateAsync().ConfigureAwait(false);

        foreach (ContainerDefinition container in _containers)
        {
            await container.Container.StartAsync().ConfigureAwait(false);
            if (container.OnCreated != null)
            {
                await container.OnCreated.Invoke(container.Container);
            }
        }
    }

    public async Task<ContainerExecutionResult> Execute()
    {
        var container = _containers.Single().Container;
        await container.StartAsync();
        long exitCode = await container.GetExitCode();
        var logs = await container.GetLogs();
        await container.StopAsync();
        await container.DisposeAsync();

        return new ContainerExecutionResult(exitCode, logs.Stdout);
    }
}