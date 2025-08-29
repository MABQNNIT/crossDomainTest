using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers;
using Star.CrossDomainTest.Common.Helpers.BatchJob;
using Star.CrossDomainTest.Common.Helpers.Container;
using Star.CrossDomainTest.Common.Helpers.Interfaces;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.CodeListEnums;

namespace Star.CrossDomainTest.Infrastructure.Helpers.TestUtil;

public abstract class TestContextBase<T, TBatchJobFacade>
    where T : IImpersonatedTestContext
    where TBatchJobFacade : IBatchJobFacade
{
    protected IContainerEnvironment Environment { get; }
    protected TestPerson TestPerson { get; }
    private readonly TBatchJobFacade _batchJobFacade;
    protected readonly IServiceProvider ServiceProvider;
    
    protected abstract T Create(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider);

    private TestContextBase(TestPerson testPerson, TBatchJobFacade batchJobFacade, IServiceProvider serviceProvider, IContainerEnvironment environment)
    {
        Environment = environment;
        TestPerson = testPerson;
        _batchJobFacade = batchJobFacade;
        ServiceProvider = serviceProvider;
    }

    protected TestContextBase(TestContextArgs<TBatchJobFacade> args) : this(args.TestPerson, args.BatchJobFacade, args.ServiceProvider, args.Environment)
    {
    }

    public T AsJobCenter(string? organisationCode = null)
    {
        ISecurityContext securityContext = new SecurityContextBuilder()
            .WithCallingAuthority(OrganisationTypeCodeList.JobCenter, organisationCode ?? TestPerson.JobCenter)
            .WithImpersonatedAuthority(OrganisationTypeCodeList.JobCenter, organisationCode ?? TestPerson.JobCenter)
            .WithCaller("fullname", "identifier", null, RequestUserTypeCodeList.Caseworker)
            .Build();

        return Create(TestPerson, securityContext, ServiceProvider);
    }

    public T AsExternalOperator(string cvr = "12345678", string? jobCenterCode = null)
    {
        ISecurityContext securityContext = new SecurityContextBuilder()
            .WithCallingAuthority(OrganisationTypeCodeList.AndenAktoer, cvr)
            .WithImpersonatedAuthority(OrganisationTypeCodeList.JobCenter, jobCenterCode ?? TestPerson.JobCenter)
            .WithCaller("fullname", "identifier", null, RequestUserTypeCodeList.Caseworker)
            .Build();

        return Create(TestPerson, securityContext, ServiceProvider);
    }

    public T AsUnemploymentFund(string? organisationCode = null)
    {
        ISecurityContext securityContext = new SecurityContextBuilder()
            .WithCallingAuthority(OrganisationTypeCodeList.AKasse, organisationCode ?? TestPerson.UnemploymentFund)
            .WithImpersonatedAuthority(OrganisationTypeCodeList.AKasse, organisationCode ?? TestPerson.UnemploymentFund)
            .WithCaller("fullname", "identifier", null, RequestUserTypeCodeList.Caseworker)
            .Build();

        return Create(TestPerson, securityContext, ServiceProvider);
    }

    public T AsStar(StarApplication starApplication = StarApplication.DFDG)
    {
        ISecurityContext securityContext = new SecurityContextBuilder()
            .WithCallingAuthority(OrganisationTypeCodeList.STAR, ((int)starApplication).ToString())
            .WithImpersonatedAuthority(OrganisationTypeCodeList.STAR, ((int)starApplication).ToString())
            .WithCaller("fullname", "identifier", null, RequestUserTypeCodeList.Caseworker)
            .Build();

        return Create(TestPerson, securityContext, ServiceProvider);
    }

    public T AsCitizen(StarApplication starApplication = StarApplication.Jobnet)
    {
        ISecurityContext securityContext = new SecurityContextBuilder()
            .WithCallingAuthority(OrganisationTypeCodeList.STAR, ((int)starApplication).ToString())
            .WithImpersonatedAuthority(OrganisationTypeCodeList.STAR, ((int)starApplication).ToString())
            .WithCaller("fullname", "identifier", null, RequestUserTypeCodeList.Caseworker)
            .Build();

        return Create(TestPerson, securityContext, ServiceProvider);
    }

    public async Task<IBatchJobResult> RunBatchJob(Func<TBatchJobFacade, IBatchJob> body, bool waitForEventsToComplete = true)
    {
        IBatchJob batchJob = body(_batchJobFacade);
        BatchJobExecutionResult batchJobResult = await batchJob.Execute(Environment);

        IEventMonitor eventMonitor = ServiceProvider.GetRequiredService<IEventMonitor>();
        await eventMonitor.WaitForAllEventsToComplete(batchJobResult.LogOutput, Environment, batchJobResult.CorrelationId, waitForEventsToComplete);

        return new BatchJobCompletedResult(batchJobResult.ReturnCode, batchJob.CorrelationId);
    }

    public Task ExecuteDbOperationAsync(Func<DbHelper, TestPerson, Task> func)
    {
        var dbHelper = new DbHelper(GetConnectionString());
        return func(dbHelper, TestPerson);
    }

    protected abstract string GetConnectionString();
}