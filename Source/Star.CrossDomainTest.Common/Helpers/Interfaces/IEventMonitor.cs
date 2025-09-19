using Star.CrossDomainTest.Common.Helpers.Container;

namespace Star.CrossDomainTest.Common.Helpers.Interfaces
{
    public interface IEventMonitor
    {
        Task<IEventMonitorScope> StartScope(IContainerEnvironment environment);
        Task WaitForAllEventsToComplete(string logOutput, IContainerEnvironment environment, Guid correlationId,
            bool waitForEventsToComplete);
    }
}