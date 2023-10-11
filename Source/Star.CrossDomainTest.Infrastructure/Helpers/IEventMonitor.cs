namespace Star.CrossDomainTest.Infrastructure.Helpers
{
    public interface IEventMonitor
    {
        Task WaitForAllEventsToComplete(IContainer container, IContainerEnvironmentBuilder containerEnvironment, Guid correlationId);
        Task WaitForAllEventsToComplete(string stdOut, IContainerEnvironmentBuilder environment, Guid correlationId);
        Task WaitForPublishedEvent(IContainer container, IContainerEnvironmentBuilder environment, PublishedEvent publishedEvent);
    }
}