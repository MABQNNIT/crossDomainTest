using DotNet.Testcontainers.Containers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

internal class ContainerExitedObserver : IDisposable
{
    private bool _isRunning = false;
    private Task? _task = null;

    private ContainerExitedObserver()
    {
    }

    public static ContainerExitedObserver Start(ICollection<IContainer> containers, CancellationTokenSource cancellationTokenSource)
    {
        var observer = new ContainerExitedObserver();
        observer.StartPrivate(containers, cancellationTokenSource);
        return observer;
    }

    private void StartPrivate(ICollection<IContainer> containers, CancellationTokenSource cancellationTokenSource)
    {
        _isRunning = true;
        _task = Task.Run(async () =>
        {
            while (_isRunning)
            {
                IContainer? exitedContainer = containers.FirstOrDefault(x => x.State == TestcontainersStates.Exited);
                if (exitedContainer is not null)
                {
                    await Console.Error.WriteLineAsync("This container has exited unexpectedly: " + exitedContainer.Name);
                    cancellationTokenSource.Cancel();
                }
                await Task.Delay(100);
            }
        });
    }

    public void Dispose()
    {
        _isRunning = false;
        _task?.Wait();
    }
}
