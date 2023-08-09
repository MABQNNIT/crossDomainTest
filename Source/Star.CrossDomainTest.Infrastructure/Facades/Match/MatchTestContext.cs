using System.Linq;

namespace Star.CrossDomainTest.Infrastructure.Facades.Match;

public class MatchTestContext : TestContextBase<MatchImpersonatedTestContext, MatchBatchJobFacade>
{
    public MatchTestContext(TestPerson testPerson, MatchBatchJobFacade batchJobFacade, IServiceProvider serviceProvider, IContainerEnvironmentBuilder containerEnvironmentBuilder)
        : base(testPerson, StarApplication.Match, batchJobFacade, serviceProvider, containerEnvironmentBuilder)
    {
    }

    protected override MatchImpersonatedTestContext Create(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
    {
        return new MatchImpersonatedTestContext(new MatchFacades(testPerson, securityContext, serviceProvider));
    }

    protected override string GetConnectionString()
    {
        return ContainerEnvironmentBuilder.Match!.Database!.GetConnectionString(true);
    }

    protected override IEnumerable<EventReceiverContainer?> EventReceiverContainers => Enumerable.Empty<EventReceiverContainer?>();
}