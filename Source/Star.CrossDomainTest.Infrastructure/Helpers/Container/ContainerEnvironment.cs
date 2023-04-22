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
        Task.WhenAll(_containers.Select(x => x.Container.StopAsync()).ToArray()).GetAwaiter().GetResult();

        _network.DeleteAsync().GetAwaiter().GetResult();
    }

    public async Task StartAll()
    {
        await _network.CreateAsync().ConfigureAwait(false);

        //await Task.WhenAll(_containers.Select(x => x.Container.StartAsync()).ToArray());

        foreach (ContainerDefinition container in _containers)
        {
            await container.Container.StartAsync();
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