namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch;

public class GdprDeleteCvBatchJob : BatchJobBase
{
    public GdprDeleteCvBatchJob(ICorrelationIdCollector correlationIdCollector) : base(correlationIdCollector)
    {
    }

    public override string Name => "JobSearch-GDPR-SletCv";

    protected override BuildBatchJobContainerDelegate? GetBatchJobContainer(IContainerEnvironment environment) => environment.JobSearch?.BatchJobRunner;
}