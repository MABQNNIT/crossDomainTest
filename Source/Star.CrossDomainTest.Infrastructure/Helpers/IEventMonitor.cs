namespace Star.CrossDomainTest.Infrastructure.Helpers
{
    public interface IEventMonitor
    {
        Task WaitForAllEventsToComplete(IContainer container, IContainerEnvironmentBuilder containerEnvironment, Guid correlationId);
        Task WaitForAllEventsToComplete(string logOutput, IContainerEnvironmentBuilder environment, Guid correlationId);
        Task WaitForAllEventsToComplete(PublishedEvent publishedEvent, IContainerEnvironmentBuilder environment);
    }
}