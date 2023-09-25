using Microsoft.Extensions.DependencyInjection;
using Star.Foundation.Framework.CodeListEnums;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

public abstract class TestContextBase<T, TBatchJobFacade>
    where T : IImpersonatedTestContext
    where TBatchJobFacade : IBatchJobFacade
{
    protected IContainerEnvironmentBuilder ContainerEnvironmentBuilder { get; }
    private readonly TestPerson _testPerson;
    private readonly TBatchJobFacade _batchJobFacade;
    protected readonly IServiceProvider ServiceProvider;

    protected abstract T Create(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider);

    private TestContextBase(TestPerson testPerson, TBatchJobFacade batchJobFacade, IServiceProvider serviceProvider, IContainerEnvironmentBuilder containerEnvironmentBuilder)
    {
        ContainerEnvironmentBuilder = containerEnvironmentBuilder;
        _testPerson = testPerson;
        _batchJobFacade = batchJobFacade;
        ServiceProvider = serviceProvider;
    }

    protected TestContextBase(TestContextArgs<TBatchJobFacade> args) : this(args.TestPerson, args.BatchJobFacade, args.ServiceProvider, args.ContainerEnvironmentBuilder)
    {
    }

    public T AsJobCenter(string? organisationCode = null)
    {
        ISecurityContext securityContext = new SecurityContextBuilder()
            .WithCallingAuthority(OrganisationTypeCodeList.JobCenter, organisationCode ?? _testPerson.JobCenter)
            .WithImpersonatedAuthority(OrganisationTypeCodeList.JobCenter, organisationCode ?? _testPerson.JobCenter)
            .WithCaller("fullname", "identifier", null, RequestUserTypeCodeList.Caseworker)
            .Build();

        return Create(_testPerson, securityContext, ServiceProvider);
    }

    public T AsExtermalOperator(string cvr = "12345678", string? jobCenterCode = null)
    {
        ISecurityContext securityContext = new SecurityContextBuilder()
            .WithCallingAuthority(OrganisationTypeCodeList.AndenAktoer, cvr)
            .WithImpersonatedAuthority(OrganisationTypeCodeList.JobCenter, jobCenterCode ?? _testPerson.JobCenter)
            .WithCaller("fullname", "identifier", null, RequestUserTypeCodeList.Caseworker)
            .Build();

        return Create(_testPerson, securityContext, ServiceProvider);
    }

    public T AsUnemploymentFund(string? organisationCode = null)
    {
        ISecurityContext securityContext = new SecurityContextBuilder()
            .WithCallingAuthority(OrganisationTypeCodeList.AKasse, organisationCode ?? _testPerson.UnemploymentFund)
            .WithImpersonatedAuthority(OrganisationTypeCodeList.AKasse, organisationCode ?? _testPerson.UnemploymentFund)
            .WithCaller("fullname", "identifier", null, RequestUserTypeCodeList.Caseworker)
            .Build();

        return Create(_testPerson, securityContext, ServiceProvider);
    }

    public T AsStar(StarApplication starApplication = StarApplication.DFDG)
    {
        ISecurityContext securityContext = new SecurityContextBuilder()
            .WithCallingAuthority(OrganisationTypeCodeList.STAR, ((int)starApplication).ToString())
            .WithImpersonatedAuthority(OrganisationTypeCodeList.STAR, ((int)starApplication).ToString())
            .WithCaller("fullname", "identifier", null, RequestUserTypeCodeList.Caseworker)
            .Build();

        return Create(_testPerson, securityContext, ServiceProvider);
    }

    public T AsCitizen(StarApplication starApplication = StarApplication.Jobnet)
    {
        ISecurityContext securityContext = new SecurityContextBuilder()
            .WithCallingAuthority(OrganisationTypeCodeList.STAR, ((int)starApplication).ToString())
            .WithImpersonatedAuthority(OrganisationTypeCodeList.STAR, ((int)starApplication).ToString())
            .WithCaller("fullname", "identifier", null, RequestUserTypeCodeList.Caseworker)
            .Build();

        return Create(_testPerson, securityContext, ServiceProvider);
    }

    public async Task<IBatchJobResult> RunBatchJob(Func<TBatchJobFacade, IBatchJob> body)
    {
        IBatchJob batchJob = body(_batchJobFacade);
        BatchJobExecutionResult batchJobResult = await batchJob.Execute(ContainerEnvironmentBuilder);

        IEventMonitor eventMonitor = ServiceProvider.GetRequiredService<IEventMonitor>();
        return new BatchJobCompletedResult(eventMonitor, batchJobResult.ReturnCode, batchJob.CorrelationId, ContainerEnvironmentBuilder, batchJobResult.LogOutput);
    }

    protected abstract string GetConnectionString();

    public async Task ExecuteDbOperationAsync(Func<DbHelper, TestPerson, Task> func)
    {
        var dbHelper = new DbHelper(GetConnectionString());
        await func(dbHelper, _testPerson);
    }

    protected abstract IEnumerable<EventReceiverContainer?> EventReceiverContainers { get; }
}