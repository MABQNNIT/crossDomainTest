namespace Star.CrossDomainTest.Infrastructure.Helpers
{
    public interface IEventMonitor
    {
        Task<IEventMonitorScope> StartScope(IContainerEnvironmentBuilder environment);
        Task WaitForAllEventsToComplete(string logOutput, IContainerEnvironmentBuilder environment, Guid correlationId);
    }
}