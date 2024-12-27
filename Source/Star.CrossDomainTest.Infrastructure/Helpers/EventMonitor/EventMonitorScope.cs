using System.CodeDom;
using Star.CrossDomainTest.Infrastructure.Helpers.Event;
using Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;

namespace Star.CrossDomainTest.Infrastructure.Helpers.EventMonitor;

internal class EventMonitorScope : EventMonitorBase, IEventMonitorScope
{
    private readonly EventWaiter _eventWaiter;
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
        //foreach (IContainer container in _environment.Containers)
        //{
        //    var logOutput = await container.GetLogsAsync();
        //    _logs.Add(container.Name, logOutput.Stdout);
        //}
    }

    private EventMonitorScope(EventWaiter eventWaiter, IContainerEnvironment environment) : base(eventWaiter)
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
        yield break;
        throw new NotImplementedException();
        //foreach (var container in _environment.Containers)
        //{
        //    var logOutput = await container.GetLogsAsync();

        //    string previousLogOutput = _logs[container.Name];
        //    if (logOutput.Stdout.Length > previousLogOutput.Length)
        //    {
        //        string diff = logOutput.Stdout.Substring(previousLogOutput.Length);
        //        var publishedEvents = ExtractPublishedEvents(diff, null);

        //        foreach (var publishedEvent in publishedEvents)
        //        {
        //            yield return publishedEvent;
        //        }
        //    }
        //}
    }
}