namespace Star.CrossDomainTest.Infrastructure.Helpers.Container
{
    public delegate IContainer BuildBatchJobContainerDelegate(string batchJobName, Guid correlationId);
}
