using Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;

namespace Star.CrossDomainTest.Infrastructure.Helpers
{
    internal class NullEventMonitorScope : IEventMonitorScope
    {
        public Task WaitForAllEventsToComplete()
        {
            return Task.CompletedTask;
        }
    }

    internal class NullEventMonitor : IEventMonitor
    {
        public Task<IEventMonitorScope> StartScope(IContainerEnvironment environment)
        {
            IEventMonitorScope returnValue = new NullEventMonitorScope();
            return Task.FromResult(returnValue);
        }

        public Task WaitForAllEventsToComplete(string logOutput, IContainerEnvironment environment, Guid correlationId, bool waitForEventsToComplete)
        {
            return Task.CompletedTask;
        }
    }
}
