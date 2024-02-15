namespace Star.CrossDomainTest.Infrastructure.Facades.SqlServer_ext;

public class SqlServerTestContext
{
    private readonly MsSqlContainer _msSqlContainer;

    public SqlServerTestContext(MsSqlContainer msSqlContainer)
    {
        _msSqlContainer = msSqlContainer;
    }

    public async Task InspectExtendedEvents(Action<IReadOnlyCollection<ExtendedEventItem>> action)
    {
        IExtendedEventWrapper wrapper = _msSqlContainer.GetExtendedEventWrapper();
        IReadOnlyCollection<ExtendedEventItem> events = await wrapper.GetExtendedEvents(_ => true);
        action(events);
    }
}