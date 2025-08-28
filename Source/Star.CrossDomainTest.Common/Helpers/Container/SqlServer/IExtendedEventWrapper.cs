namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.SqlServer;

public interface IExtendedEventWrapper
{
    Task StartExtendedEvents();
    Task StopExtendedEvents();
    Task<IReadOnlyCollection<ExtendedEventItem>> GetExtendedEvents(Func<ExtendedEventItem, bool> filter);
}