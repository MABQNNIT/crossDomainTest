using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.SqlServer;
using Star.EksternKommunikation.CrossDomainTest;
using Star.Foundation.Framework.CodeListEnums;
using Star.Foundation.Framework.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DotNet.Testcontainers.Containers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.EventReceiver;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksternKommunikation;

public class EksternKommunikationTestContext : TestContextBase<EksternKommunikationImpersonatedTestContext, EksternKommunikationBatchJobFacade>
{
    private readonly ISubscriptionBuilder _subscriptionBuilder;
    protected sealed override string GetConnectionString()
    {
        return ContainerEnvironmentBuilder.EksternKommunikation!.Database!.GetConnectionString(true);
    }

    protected override IEnumerable<EventReceiverContainer?> EventReceiverContainers => new[]
    {
        ContainerEnvironmentBuilder.EksternKommunikation!.EksterneDataEventReceiver,
        ContainerEnvironmentBuilder.EksternKommunikation!.Foundation,
        ContainerEnvironmentBuilder.EksternKommunikation!.BorgerkommunikationEventReceiver,
        ContainerEnvironmentBuilder.EksternKommunikation!.VisiteringOgStatusEventReceiver
    };

    public EksternKommunikationTestContext(Helpers.TestPerson testPerson, EksternKommunikationBatchJobFacade batchJobFacade, IServiceProvider serviceProvider, IContainerEnvironmentBuilder containerEnvironmentBuilder)
        : base(testPerson, StarApplication.EksternKommunikation, batchJobFacade, serviceProvider, containerEnvironmentBuilder)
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
    
        await dbHelper.Insert("ClientSystemCertificate", new { CertificateId = (int?)queryResult, ClientSystemTypeId = (int) clientSystemType });
    }

    protected override EksternKommunikationImpersonatedTestContext Create(Helpers.TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
    {
        return new EksternKommunikationImpersonatedTestContext(new EksternKommunikationFacades(testPerson, securityContext, serviceProvider));
    }

    public async Task WaitForConsumedFoundationEventFrom(StarApplication publisherApplication, int timeoutInMilliseconds = 20_000)
    {
        IContainer? container = EventReceiverContainers
            .Where(x => x is not null)
            .SingleOrDefault(x => x.Image.FullName.Contains("eksternkommunikation-foundation-eventreceiver"));

        if (container is null)
        {
            throw new ArgumentException($"Cannot find eksternkommunikation event receiver for handling foundation events. Make sure that the event receiver has been started via '{nameof(IContainerEnvironmentBuilderStep.WithEksternkommunikationFromFoundationEventReceiver)}'.");
        }

        var waiter = new EventWaiter(ServiceProvider.GetRequiredService<ICorrelationIdCollector>(), ServiceProvider.GetRequiredService<ILogger<EventWaiter>>());
        await waiter.WaitForConsumedEvent(container, publisherApplication, timeoutInMilliseconds);
    }

    public ISubscriptionBuilder GetSubscriptionBuilder() => _subscriptionBuilder;
}