namespace Star.CrossDomainTest.Infrastructure.Facades.Kontaktforloeb;

public class KontaktforloebTestContext : TestContextBase<KontaktforloebImpersonatedTestContext, KontaktforloebBatchJobFacade>
{
    public KontaktforloebTestContext(TestPerson testPerson, KontaktforloebBatchJobFacade batchJobFacade, IServiceProvider serviceProvider, IContainerEnvironmentBuilder containerEnvironmentBuilder)
        : base(testPerson, StarApplication.Kontaktforloeb, batchJobFacade, serviceProvider, containerEnvironmentBuilder)
    {
    }

    protected override KontaktforloebImpersonatedTestContext Create(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
    {
        return new KontaktforloebImpersonatedTestContext(new KontaktforloebFacades(testPerson, securityContext, serviceProvider));
    }

    protected override string GetConnectionString()
    {
        return ContainerEnvironmentBuilder.Kontaktforloeb!.Database!.GetConnectionString(true);
    }

    protected override IEnumerable<EventReceiverContainer?> EventReceiverContainers => new[]
    {
        ContainerEnvironmentBuilder.Kontaktforloeb!.EventReceiverBorgerkomm,
        ContainerEnvironmentBuilder.Kontaktforloeb!.EventReceiverVisiteringOgStatus,
        ContainerEnvironmentBuilder.Kontaktforloeb!.EventReceiverEksterneData,
    };
}