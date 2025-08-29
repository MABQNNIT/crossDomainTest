namespace Star.CrossDomainTest.Common.Helpers.Interfaces;

public interface IEventMonitorScope
{
    Task WaitForAllEventsToComplete();
}
