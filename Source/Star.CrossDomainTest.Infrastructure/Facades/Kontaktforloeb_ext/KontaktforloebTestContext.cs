using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.Kontaktforloeb_ext;

public class KontaktforloebTestContext : TestContextBase<KontaktforloebImpersonatedTestContext, KontaktforloebBatchJobFacade>
{
    public KontaktforloebTestContext(TestContextArgs<KontaktforloebBatchJobFacade> args)
        : base(args)
    {
    }

    protected override KontaktforloebImpersonatedTestContext Create(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
    {
        IEventMonitor eventMonitor = ServiceProvider.GetRequiredService<IEventMonitor>();
        ICorrelationIdCollector correlationIdCollector = ServiceProvider.GetRequiredService<ICorrelationIdCollector>();
        return new KontaktforloebImpersonatedTestContext(new KontaktforloebFacades(testPerson, securityContext, serviceProvider), Environment, eventMonitor, correlationIdCollector);
    }

    protected override string GetConnectionString()
    {
        return Environment.Kontaktforloeb!.Database!.GetConnectionString(true);
    }

    protected override IEnumerable<EventReceiverContainer?> EventReceiverContainers => Environment.Kontaktforloeb.GetEventReceiverContainers();
}