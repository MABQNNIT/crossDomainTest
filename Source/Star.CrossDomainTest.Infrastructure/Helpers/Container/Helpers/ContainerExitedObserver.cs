using Docker.DotNet;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.Helpers;

internal class ContainerExitedObserver : IDisposable
{
    private bool _isRunning;
    private Task? _task;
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
        _isRunning = true;
        _task = Task.Run(async () =>
        {
            while (_isRunning)
            {
                var exitedContainer = containers.FirstOrDefault(x => x.State == TestcontainersStates.Exited);

                if (exitedContainer is not null &&
                    !exitedContainer.Name.Contains(ContainerEnvironmentBuilder.InitContainer))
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
                    var logs = await multiplexedStream.ReadOutputToEndAsync(CancellationToken.None);

                    ContainerExitedErrorMessage = "Container has exited unexpectedly: " + exitedContainer.Name +
                                                  "\nLogs:\n" + logs.stdout + "\n" + logs.stderr;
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