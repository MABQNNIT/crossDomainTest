using DotNet.Testcontainers.Networks;
using DotNet.Testcontainers.Volumes;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DotNet.Testcontainers.Containers;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

/// <summary>
/// Describes a running environment
/// </summary>
public class ContainerEnvironment : IDisposable
{
    public ICollection<IContainer> Containers { get; }
    private readonly INetwork _network;
    private readonly IVolume _sslTrustStore;

    public ContainerEnvironment(ICollection<IContainer> containers, INetwork network, IVolume sslTrustStore)
    {
        Containers = containers;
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

        foreach (IContainer container in Containers)
        {
            await container.StartAsync();
        }
    }
}