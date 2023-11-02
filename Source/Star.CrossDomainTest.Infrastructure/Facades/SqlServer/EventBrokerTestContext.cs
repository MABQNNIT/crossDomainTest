namespace Star.CrossDomainTest.Infrastructure.Facades.SqlServer;

public class SqlServerTestContext
{
    private readonly MsSqlContainer _msSqlContainer;

    public SqlServerTestContext(MsSqlContainer msSqlContainer)
    {
        _msSqlContainer = msSqlContainer;
    }

    public async Task InspectExtendedEvents(Action<IReadOnlyCollection<ExtentedEventItem>> action)
    {
        IExtentedEventWrapper wrapper = _msSqlContainer.GetExtentedEventWrapper();
        IReadOnlyCollection<ExtentedEventItem> events = await wrapper.GetExtendedEvents(_ => true);
        action(events);
    }
}