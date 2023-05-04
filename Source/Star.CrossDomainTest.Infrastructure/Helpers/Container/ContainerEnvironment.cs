using DotNet.Testcontainers.Networks;
using DotNet.Testcontainers.Volumes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public class ContainerEnvironment : IDisposable
{
    public readonly ICollection<ContainerDefinition> _containers;
    private readonly INetwork _network;
    private readonly IVolume _sslTrustStore;

    public ContainerEnvironment(ICollection<ContainerDefinition> containers, INetwork network, IVolume sslTrustStore)
    {
        _containers = containers;
        _network = network;
        _sslTrustStore = sslTrustStore;
    }

    public void Dispose()
    {
        //Task.WhenAll(_containers.Select(x => x.Container.StopAsync()).ToArray()).GetAwaiter().GetResult();

        //_network.DeleteAsync().GetAwaiter().GetResult();
        //_sslTrustStore.DeleteAsync().GetAwaiter().GetResult();
    }

    public async Task StartAll()
    {
        await _network.CreateAsync().ConfigureAwait(false);
        await _sslTrustStore.CreateAsync().ConfigureAwait(false);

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
        long exitCode = await container.GetExitCodeAsync();
        var logs = await container.GetLogsAsync();
        await container.StopAsync();
        await container.DisposeAsync();

        return new ContainerExecutionResult(exitCode, logs.Stdout);
    }
}