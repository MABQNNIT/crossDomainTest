using Star.CrossDomainTest.Infrastructure.Helpers;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksterneData
{
    public class EksterneDataBatchJobFacade : IBatchJobFacade
    {
        private readonly ICorrelationIdCollector _correlationIdCollector;

        public EksterneDataBatchJobFacade(ICorrelationIdCollector correlationIdCollector)
        {
            _correlationIdCollector = correlationIdCollector;
        }

        public BorgerstamdataOpdateretEventV2BatchJob EventPublisherWithBorgerstamdataOpdateretEventV2 => new(_correlationIdCollector);
    }
}