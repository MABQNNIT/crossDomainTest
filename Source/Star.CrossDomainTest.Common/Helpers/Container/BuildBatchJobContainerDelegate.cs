using Star.CrossDomainTest.Common.Helpers.EventMonitor;

namespace Star.CrossDomainTest.Common.Helpers.Container
{
    public delegate IContainer BuildBatchJobContainerDelegate(string batchJobName, Guid correlationId);
}
