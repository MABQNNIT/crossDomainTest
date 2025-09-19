using Star.CrossDomainTest.Common.Helpers.Container.SqlServer;

namespace Star.CrossDomainTest.Infrastructure.Facades.SqlServer_ext;

public class SqlServerTestContext
{
    public async Task InspectExtendedEvents(Action<IReadOnlyCollection<ExtendedEventItem>> action)
    {
        throw new NotImplementedException();
        //IExtendedEventWrapper wrapper = _msSqlContainer.GetExtendedEventWrapper();
        //IReadOnlyCollection<ExtendedEventItem> events = await wrapper.GetExtendedEvents(_ => true);
        //action(events);
    }
}