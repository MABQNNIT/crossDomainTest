namespace Star.CrossDomainTest.Infrastructure.Helpers;

internal class EventMonitorScope : EventMonitorBase, IEventMonitorScope
{
    private readonly EventWaiter _eventWaiter;
    private readonly Dictionary<string, string> _logs;
    private readonly IContainerEnvironmentBuilder _environment;

    public static async Task<IEventMonitorScope> Start(EventWaiter eventWaiter, IContainerEnvironmentBuilder environment)
    {
        var scope = new EventMonitorScope(eventWaiter, environment);
        await scope.Start();
        return scope;
    }

    private async Task Start()
    {
        foreach (var container in _environment.Containers)
        {
            var logOutput = await container.GetLogsAsync();
            _logs.Add(container.Name, logOutput.Stdout);
        }
    }

    private EventMonitorScope(EventWaiter eventWaiter, IContainerEnvironmentBuilder environment) : base(eventWaiter)
    {
        _logs = new Dictionary<string, string>();
        _eventWaiter = eventWaiter;
        _environment = environment;
    }

    public async Task WaitForAllEventsToComplete()
    {
        await foreach (PublishedEvent publishedEvent in GetPublishedEvents())
        {
            await WaitForAllEventsToComplete(publishedEvent, _environment);
        }
    }

    private async IAsyncEnumerable<PublishedEvent> GetPublishedEvents()
    {
        foreach (var container in _environment.Containers)
        {
            var logOutput = await container.GetLogsAsync();

            string previousLogOutput = _logs[container.Name];
            if (logOutput.Stdout.Length > previousLogOutput.Length)
            {
                string diff = logOutput.Stdout.Substring(previousLogOutput.Length);
                var publishedEvents = ExtractPublishedEvents(diff, null);

                foreach (var publishedEvent in publishedEvents)
                {
                    yield return publishedEvent;
                }
            }
        }
    }
}