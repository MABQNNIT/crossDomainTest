using Microsoft.Extensions.DependencyInjection;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

public record TestContextArgs<TBatchJobFacade>(TestPerson TestPerson, IServiceProvider ServiceProvider, IContainerEnvironment Environment, TBatchJobFacade BatchJobFacade)
    where TBatchJobFacade : IBatchJobFacade
{
    public static TestContextArgs<T> Create<T>(TestPerson testPerson, IServiceProvider serviceProvider, IContainerEnvironment environment)
        where T : IBatchJobFacade
    {
        return new TestContextArgs<T>(testPerson, serviceProvider, environment, serviceProvider.GetRequiredService<T>());
    }
}