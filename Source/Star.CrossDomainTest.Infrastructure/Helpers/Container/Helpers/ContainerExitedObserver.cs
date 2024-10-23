using Docker.DotNet;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.Helpers;

internal class ContainerExitedObserver : IAsyncDisposable
{
    private Task? _task;
    private CancellationTokenSource? _cancellationTokenSource;
    public string? ContainerExitedErrorMessage { get; private set; }

    private ContainerExitedObserver()
    {
    }

    public static ContainerExitedObserver Start(ICollection<IContainer> containers,
        CancellationTokenSource cancellationTokenSource)
    {
        var observer = new ContainerExitedObserver();
        observer.StartPrivate(containers, cancellationTokenSource);
        return observer;
    }

    private void StartPrivate(ICollection<IContainer> containers, CancellationTokenSource cancellationTokenSource)
    {
        var registeredContainers = containers.ToArray();
        _cancellationTokenSource = cancellationTokenSource;
        _task = Task.Run(async () =>
        {
            while(!_cancellationTokenSource.IsCancellationRequested)
            {
                var exitedContainer = Array.Find(registeredContainers, x => x.State == TestcontainersStates.Exited);
                if (exitedContainer?.Name.Contains(ContainerEnvironmentBuilder.InitContainer) == false)
                {
                    // Create a Docker client
                    var dockerClient = new DockerClientConfiguration().CreateClient();

                    // Get the logs of the container
                    var logsParameters = new ContainerLogsParameters
                    {
                        ShowStdout = true,
                        ShowStderr = true
                    };

                    // The second argument is false because the container was not created with a TTY
                    var multiplexedStream =
                        await dockerClient.Containers.GetContainerLogsAsync(exitedContainer.Id, false, logsParameters);
                    var (stdout, stderr) = await multiplexedStream.ReadOutputToEndAsync(CancellationToken.None);

                    var sb = new StringBuilder();
                    sb.Append("Container has exited unexpectedly: ").AppendLine(exitedContainer.Name)
                        .AppendLine("Logs:")
                        .AppendLine(stdout)
                        .AppendLine(stderr);
                    ContainerExitedErrorMessage = sb.ToString();
                    await Console.Error.WriteLineAsync(ContainerExitedErrorMessage);
                    await cancellationTokenSource.CancelAsync();
                }

                if (!cancellationTokenSource.IsCancellationRequested)
                {
                    await Task.Delay(100);
                }
            }
        });
    }

    public async ValueTask DisposeAsync()
    {
        if (_cancellationTokenSource is not null)
        {
            await _cancellationTokenSource.CancelAsync();
        }
        
        if (_task is not null)
        {
            await _task;
        }
    }
}