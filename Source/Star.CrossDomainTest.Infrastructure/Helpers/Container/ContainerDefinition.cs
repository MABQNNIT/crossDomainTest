using DotNet.Testcontainers.Containers;
using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

[DebuggerDisplay("{container.Name}")]
public class ContainerDefinition
{
    public ContainerDefinition(IContainer container, Func<IContainer, Task>? onCreated = null)
    {
        Container = container;
        OnCreated = onCreated;
    }

    public IContainer Container { get; }
    public Func<IContainer, Task>? OnCreated { get; }
}
