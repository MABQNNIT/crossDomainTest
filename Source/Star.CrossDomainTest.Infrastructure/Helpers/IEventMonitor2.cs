namespace Star.CrossDomainTest.Infrastructure.Helpers
{
    public interface IEventMonitor2
    {
        Task<IEventMonitorScope> Start(IContainerEnvironmentBuilder environment);
    }
}