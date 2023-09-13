using Microsoft.Extensions.DependencyInjection;
using Star.EksternKommunikation.CrossDomainTest;
using Star.Foundation.Framework.CodeListEnums;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksternKommunikation;

public class EksternKommunikationTestContext : TestContextBase<EksternKommunikationImpersonatedTestContext, EksternKommunikationBatchJobFacade>
{
    private readonly ISubscriptionBuilder _subscriptionBuilder;

    protected sealed override string GetConnectionString()
    {
        return ContainerEnvironmentBuilder.EksternKommunikation!.Database!.GetConnectionString(true);
    }

    protected override IEnumerable<EventReceiverContainer?> EventReceiverContainers => ContainerEnvironmentBuilder.EksternKommunikation.GetEventReceiverContainers();

    public EksternKommunikationTestContext(Helpers.TestPerson testPerson, EksternKommunikationBatchJobFacade batchJobFacade, IServiceProvider serviceProvider, IContainerEnvironmentBuilder containerEnvironmentBuilder)
        : base(testPerson, batchJobFacade, serviceProvider, containerEnvironmentBuilder)
    {
        _subscriptionBuilder = new SubscriptionBuilderFactory().Create(GetConnectionString());
    }

    public async Task StoreClientSystemCertificate(string certificateSerialNumber, ClientSystemTypeCodeList clientSystemType)
    {
        var dbHelper = new DbHelper(GetConnectionString());
        await dbHelper.Insert("Certificate", new { SerialNumber = certificateSerialNumber });

        object? queryResult = null;

        await dbHelper.QueryAsync(cmd =>
        {
            cmd.CommandText = $"SELECT [Id] FROM [Certificate] WHERE [SerialNumber] = '{certificateSerialNumber}'";
            queryResult = cmd.ExecuteScalar();
        });

        await dbHelper.Insert("ClientSystemCertificate", new { CertificateId = (int?)queryResult, ClientSystemTypeId = (int)clientSystemType });
    }

    protected override EksternKommunikationImpersonatedTestContext Create(Helpers.TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
    {
        IEventMonitor eventMonitor = ServiceProvider.GetRequiredService<IEventMonitor>();
        ICorrelationIdCollector correlationIdCollector = ServiceProvider.GetRequiredService<ICorrelationIdCollector>();
        return new EksternKommunikationImpersonatedTestContext(new EksternKommunikationFacades(testPerson, securityContext, serviceProvider), ContainerEnvironmentBuilder, eventMonitor, correlationIdCollector);
    }

    public ISubscriptionBuilder GetSubscriptionBuilder() => _subscriptionBuilder;
}