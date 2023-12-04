namespace Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;

public interface IEventMonitorScope
{
    Task WaitForAllEventsToComplete();
}
