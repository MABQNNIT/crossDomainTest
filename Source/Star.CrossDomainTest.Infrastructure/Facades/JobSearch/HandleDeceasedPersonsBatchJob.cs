namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch;

public class HandleDeceasedPersonsBatchJob : BatchJobBase
{
    public HandleDeceasedPersonsBatchJob(ICorrelationIdCollector correlationIdCollector) : base(correlationIdCollector)
    {
    }

    public override string Name => "JobSearch-HandleDeceasedPersons";

    protected override BuildBatchJobContainerDelegate? GetBatchJobContainer(IContainerEnvironment environment) => environment.JobSearch?.BatchJobRunner;
}