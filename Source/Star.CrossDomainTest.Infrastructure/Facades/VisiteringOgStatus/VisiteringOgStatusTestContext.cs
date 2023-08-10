namespace Star.CrossDomainTest.Infrastructure.Facades.VisiteringOgStatus;

public class VisiteringOgStatusTestContext : TestContextBase<VisiteringOgStatusImpersonatedTestContext, VisiteringOgStatusBatchJobFacade>
{
    public VisiteringOgStatusTestContext(TestPerson testPerson, VisiteringOgStatusBatchJobFacade batchJobFacade, IServiceProvider serviceProvider, IContainerEnvironmentBuilder containerEnvironmentBuilder)
        : base(testPerson, StarApplication.VisiteringOgStatus, batchJobFacade, serviceProvider, containerEnvironmentBuilder)
    {
    }

    protected override VisiteringOgStatusImpersonatedTestContext Create(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
    {
        return new VisiteringOgStatusImpersonatedTestContext(new VisiteringOgStatusFacades(testPerson, securityContext, serviceProvider));
    }

    protected override string GetConnectionString()
    {
        return ContainerEnvironmentBuilder.VisiteringOgStatus!.Database!.GetConnectionString(true);
    }

    protected override IEnumerable<EventReceiverContainer?> EventReceiverContainers => new[]
    {
        ContainerEnvironmentBuilder.VisiteringOgStatus!.EventReceiverBorgerkomm,
        ContainerEnvironmentBuilder.VisiteringOgStatus!.EventReceiverEksterneData,
        ContainerEnvironmentBuilder.VisiteringOgStatus!.EventReceiverDFDG,
    };
}