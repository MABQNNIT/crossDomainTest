using Star.CrossDomainTest.Common.Helpers.Container;
using Star.CrossDomainTest.Common.Helpers.Event;
using Star.CrossDomainTest.Common.Helpers.Interfaces;
using Star.CrossDomainTest.Infrastructure.Helpers.Event;

namespace Star.CrossDomainTest.Infrastructure.Helpers.EventMonitor;

internal class EventMonitorScope : EventMonitorBase, IEventMonitorScope
{
    private readonly Dictionary<string, string> _logs;
    private readonly IContainerEnvironment _environment;

    public static async Task<IEventMonitorScope> Start(EventWaiter eventWaiter, IContainerEnvironment environment)
    {
        var scope = new EventMonitorScope(eventWaiter, environment);
        await scope.Start();
        return scope;
    }

    private async Task Start()
    {
        await foreach (var logOutput in LogReader.GetLogs(_environment.ActiveEnvironments))
        {
            _logs.Add(logOutput.ContainerName, logOutput.Logs);
        }
    }

    private EventMonitorScope(EventWaiter eventWaiter, IContainerEnvironment environment) : base(eventWaiter)
    {
        _logs = new Dictionary<string, string>();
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
        await foreach (var container in LogReader.GetLogs(_environment.ActiveEnvironments))
        {
            string previousLogOutput = _logs[container.ContainerName];
            if (container.Logs.Length > previousLogOutput.Length)
            {
                if (container.ContainerName.Contains("borgerkommunikation"))
                {

                }
                string diff = container.Logs.Substring(previousLogOutput.Length);
                var publishedEvents = ExtractPublishedEvents(diff, null).ToList();

                foreach (var publishedEvent in publishedEvents)
                {
                    yield return publishedEvent;
                }
            }
        }
    }
}