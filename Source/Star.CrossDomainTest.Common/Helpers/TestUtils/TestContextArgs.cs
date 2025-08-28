using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;

namespace Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;

public record TestContextArgs<TBatchJobFacade>(TestPerson TestPerson, IServiceProvider ServiceProvider, IContainerEnvironment Environment, TBatchJobFacade BatchJobFacade)
    where TBatchJobFacade : IBatchJobFacade
{
    public static TestContextArgs<T> Create<T>(TestPerson testPerson, IServiceProvider serviceProvider, IContainerEnvironment environment)
        where T : IBatchJobFacade
    {
        return new TestContextArgs<T>(testPerson, serviceProvider, environment, serviceProvider.GetRequiredService<T>());
    }
}