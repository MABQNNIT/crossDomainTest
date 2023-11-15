//namespace Star.CrossDomainTest.Infrastructure.Facades.EksterneData;

//public class JobSearch_HandleDeceasedPersonsBatchJob : BatchJobBase
//{
//    public JobSearch_HandleDeceasedPersonsBatchJob(ICorrelationIdCollector correlationIdCollector) : base(correlationIdCollector)
//    {
//    }

//    public override string Name => "JobSearch-HandleDeceasedPersons";

//    protected override IContainer GetContainer(IContainerEnvironmentBuilder environment, Guid correlationId)
//    {
//        // TODO: Nedenstående skal ændres til noget med JobSearch
//        return environment.WithEksterneDataEventPublisher(this, correlationId);
//    }
//}