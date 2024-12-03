using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using System.ComponentModel.DataAnnotations;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch_ext;

public class JobSearchTestContext : TestContextBase<JobSearchImpersonatedTestContext, JobSearchBatchJobFacade>
{
    public JobSearchTestContext(TestContextArgs<JobSearchBatchJobFacade> args) : base(args)
    {
    }

    protected override JobSearchImpersonatedTestContext Create(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
    {
        IEventMonitor eventMonitor = ServiceProvider.GetRequiredService<IEventMonitor>();
        ICorrelationIdCollector correlationIdCollector = ServiceProvider.GetRequiredService<ICorrelationIdCollector>();
        return new JobSearchImpersonatedTestContext(new JobSearchFacades(testPerson, securityContext, serviceProvider), Environment, eventMonitor, correlationIdCollector);
    }

    protected override string GetConnectionString()
    {
        return Environment.JobSearch!.Database!.GetConnectionString(true);
    }

    protected override IEnumerable<EventReceiverContainer?> EventReceiverContainers => Environment.JobSearch.GetEventReceiverContainers();

    public Task ExecuteDbOperationInDatabaseAsync(Func<DbHelper, Task> func)
    {
        var dbHelper = new DbHelper(Environment.JobSearch.Database!.GetConnectionString(true));
        return func(dbHelper);
    }

    public static Task InsertConceptUriDa(DbHelper dbHelper)
    {                  
        return dbHelper.Insert("Jobsearch.ExternalData.Occupation", new
        {
            ParentConceptUriDa = "",
            ConceptUriDa = "http://data.star.dk/esco/occupation/88f9ea64-3b98-4a98-b0a9-dde1208e1768",
            EscoStarStatus = 1,
            IscoGroup = "1234",
            Code = "1234",
            PreferredLabelDa = "",
            DescriptionDa = "",
            ValidFrom = DateTime.Now.AddMonths(-1),
            ValidTo = DateTime.Now.AddMonths(1)
        });
    }
}