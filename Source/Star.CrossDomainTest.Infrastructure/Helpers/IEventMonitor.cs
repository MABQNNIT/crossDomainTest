namespace Star.CrossDomainTest.Infrastructure.Helpers
{
    public interface IEventMonitor
    {
        Task<IEventMonitorScope> StartScope(IContainerEnvironment environment);
        Task WaitForAllEventsToComplete(string logOutput, IContainerEnvironment environment, Guid correlationId);
    }
}