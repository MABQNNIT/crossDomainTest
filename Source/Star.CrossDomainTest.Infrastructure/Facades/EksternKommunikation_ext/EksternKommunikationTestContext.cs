using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.EksternKommunikation.CrossDomainTest;
using Star.Foundation.Framework.CodeListEnums;
using TestPerson = Star.CrossDomainTest.Infrastructure.Helpers.TestUtils.TestPerson;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksternKommunikation_ext;

public class EksternKommunikationTestContext : TestContextBase<EksternKommunikationImpersonatedTestContext, EksternKommunikationBatchJobFacade>
{
    private readonly ISubscriptionBuilder _subscriptionBuilder;

    protected sealed override string GetConnectionString()
    {
        return Environment.EksternKommunikation!.Database!.GetConnectionString(true);
    }

    protected override IEnumerable<EventReceiverContainer?> EventReceiverContainers => Environment.EksternKommunikation.GetEventReceiverContainers();

    public EksternKommunikationTestContext(TestContextArgs<EksternKommunikationBatchJobFacade> args)
        : base(args)
    {
        _subscriptionBuilder = new SubscriptionBuilderFactory().Create(GetConnectionString());
    }

    public async Task StoreClientSystemCertificate(string certificateSerialNumber, ClientSystemTypeCodeList clientSystemType)
    {
        var dbHelper = new DbHelper(GetConnectionString());
        await dbHelper.Insert("Certificate", new { SerialNumber = certificateSerialNumber });

        object? queryResult = null;

        await dbHelper.ExecuteSqlCommandAsync(async cmd =>
        {
            cmd.CommandText = $"SELECT [Id] FROM [Certificate] WHERE [SerialNumber] = '{certificateSerialNumber}'";
            queryResult = await cmd.ExecuteScalarAsync();
        });

        await dbHelper.Insert("ClientSystemCertificate", new { CertificateId = (int?)queryResult, ClientSystemTypeId = (int)clientSystemType });
    }

    protected override EksternKommunikationImpersonatedTestContext Create(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
    {
        IEventMonitor eventMonitor = ServiceProvider.GetRequiredService<IEventMonitor>();
        ICorrelationIdCollector correlationIdCollector = ServiceProvider.GetRequiredService<ICorrelationIdCollector>();
        return new EksternKommunikationImpersonatedTestContext(new EksternKommunikationFacades(testPerson, securityContext, serviceProvider), Environment, eventMonitor, correlationIdCollector);
    }

    public ISubscriptionBuilder GetSubscriptionBuilder() => _subscriptionBuilder;
}