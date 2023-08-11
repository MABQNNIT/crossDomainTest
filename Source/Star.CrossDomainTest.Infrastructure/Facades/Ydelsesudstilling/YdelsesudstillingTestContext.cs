namespace Star.CrossDomainTest.Infrastructure.Facades.Ydelsesudstilling;

public class YdelsesudstillingTestContext : TestContextBase<YdelsesudstillingImpersonatedTestContext, YdelsesudstillingBatchJobFacade>
{
    public YdelsesudstillingTestContext(TestPerson testPerson, YdelsesudstillingBatchJobFacade batchJobFacade, IServiceProvider serviceProvider, IContainerEnvironmentBuilder containerEnvironmentBuilder)
        : base(testPerson, StarApplication.Ydelsesudstilling, batchJobFacade, serviceProvider, containerEnvironmentBuilder)
    {
    }

    protected override YdelsesudstillingImpersonatedTestContext Create(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
    {
        return new YdelsesudstillingImpersonatedTestContext(new YdelsesudstillingFacades(testPerson, securityContext, serviceProvider));
    }

    protected override string GetConnectionString()
    {
        return ContainerEnvironmentBuilder.Ydelsesudstilling!.Database!.GetConnectionString(true);
    }

    protected override IEnumerable<EventReceiverContainer?> EventReceiverContainers => new[]
    {
        ContainerEnvironmentBuilder.Ydelsesudstilling.EventReceiverBorgerkomm,
        ContainerEnvironmentBuilder.Ydelsesudstilling.EventReceiverVisiteringOgStatus,
        ContainerEnvironmentBuilder.Ydelsesudstilling.EventReceiverEksterneData,
        ContainerEnvironmentBuilder.Ydelsesudstilling.EventReceiverTaxonomy,
    };
}