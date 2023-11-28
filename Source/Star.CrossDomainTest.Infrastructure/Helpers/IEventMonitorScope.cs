namespace Star.CrossDomainTest.Infrastructure.Helpers;

public interface IEventMonitorScope
{
    Task WaitForAllEventsToComplete();
}
