using Star.CrossDomainTest.Infrastructure.Helpers.Container;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Interfaces
{
    public interface IEventMonitor
    {
        Task<IEventMonitorScope> StartScope(IContainerEnvironment environment);
        Task WaitForAllEventsToComplete(string logOutput, IContainerEnvironment environment, Guid correlationId,
            bool waitForEventsToComplete);
    }
}