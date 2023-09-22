using Microsoft.Extensions.DependencyInjection;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

public record TestContextArgs<TBatchJobFacade>(TestPerson TestPerson, IServiceProvider ServiceProvider,
    IContainerEnvironmentBuilder ContainerEnvironmentBuilder, TBatchJobFacade BatchJobFacade)
    where TBatchJobFacade : IBatchJobFacade
{
    public static TestContextArgs<T> Create<T>(TestPerson testPerson, IServiceProvider serviceProvider, IContainerEnvironmentBuilder containerEnvironmentBuilder)
        where T : IBatchJobFacade
    {
        return new TestContextArgs<T>(testPerson, serviceProvider, containerEnvironmentBuilder, serviceProvider.GetRequiredService<T>());
    }
}