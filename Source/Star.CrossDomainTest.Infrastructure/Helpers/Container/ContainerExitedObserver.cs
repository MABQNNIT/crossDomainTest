namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

internal class ContainerExitedObserver : IDisposable
{
    private bool _isRunning = false;
    private Task? _task = null;
    public string? ContainerExitedErrorMessage { get; private set; }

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
                    ContainerExitedErrorMessage = "Container has exited unexpectedly: " + exitedContainer.Name;
                    await Console.Error.WriteLineAsync(ContainerExitedErrorMessage);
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
