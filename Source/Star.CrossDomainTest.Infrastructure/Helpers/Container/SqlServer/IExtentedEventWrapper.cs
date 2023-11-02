namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.SqlServer;

public interface IExtentedEventWrapper
{
    Task StartExtentedEvents();
    Task StopExtentedEvents();
    Task<IReadOnlyCollection<ExtentedEventItem>> GetExtendedEvents(Func<ExtentedEventItem, bool> filter);
}