using DotNet.Testcontainers.Containers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.SqlServer;
using Star.Foundation.Framework.CodeListEnums;
using Star.Foundation.Framework.Cqs.BatchJob;
using Star.Foundation.Framework.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

public abstract class TestContextBase<T, TBatchJobFacade>
    where T : IImpersonatedTestContext
    where TBatchJobFacade : IBatchJobFacade
{
    protected IContainerEnvironmentBuilder ContainerEnvironmentBuilder { get; }
    private readonly TestPerson _testPerson;
    private readonly StarApplication _application;
    private readonly TBatchJobFacade _batchJobFacade;
    private readonly IServiceProvider _serviceProvider;

    protected abstract T Create(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider);

    protected TestContextBase(TestPerson testPerson, StarApplication application, TBatchJobFacade batchJobFacade, IServiceProvider serviceProvider, IContainerEnvironmentBuilder containerEnvironmentBuilder)
    {
        ContainerEnvironmentBuilder = containerEnvironmentBuilder;
        _testPerson = testPerson;
        _application = application;
        _batchJobFacade = batchJobFacade;
        _serviceProvider = serviceProvider;
    }

    public T AsJobCenter(string? organisationCode = null)
    {
        ISecurityContext securityContext = new SecurityContextBuilder()
            .WithCallingAuthority(OrganisationTypeCodeList.JobCenter, organisationCode ?? _testPerson.JobCenter)
            .WithImpersonatedAuthority(OrganisationTypeCodeList.JobCenter, organisationCode ?? _testPerson.JobCenter)
            .WithCaller("fullname", "identifier", null, RequestUserTypeCodeList.Caseworker)
            .Build();

        return Create(_testPerson, securityContext, _serviceProvider);
    }

    public T AsUnemploymentFund(string? organisationCode = null)
    {
        ISecurityContext securityContext = new SecurityContextBuilder()
            .WithCallingAuthority(OrganisationTypeCodeList.AKasse, organisationCode ?? _testPerson.UnemploymentFund)
            .WithImpersonatedAuthority(OrganisationTypeCodeList.AKasse, organisationCode ?? _testPerson.UnemploymentFund)
            .WithCaller("fullname", "identifier", null, RequestUserTypeCodeList.Caseworker)
            .Build();

        return Create(_testPerson, securityContext, _serviceProvider);
    }

    public T AsStar(StarApplication starApplication = StarApplication.DFDG)
    {
        ISecurityContext securityContext = new SecurityContextBuilder()
            .WithCallingAuthority(OrganisationTypeCodeList.STAR, ((int)starApplication).ToString())
            .WithImpersonatedAuthority(OrganisationTypeCodeList.STAR, ((int)starApplication).ToString())
            .WithCaller("fullname", "identifier", null, RequestUserTypeCodeList.Caseworker)
            .Build();

        return Create(_testPerson, securityContext, _serviceProvider);
    }

    public T AsCitizen(StarApplication starApplication = StarApplication.DFDG)
    {
        ISecurityContext securityContext = new SecurityContextBuilder()
            .WithCallingAuthority(OrganisationTypeCodeList.STAR, ((int)starApplication).ToString())
            .WithImpersonatedAuthority(OrganisationTypeCodeList.STAR, ((int)starApplication).ToString())
            .WithCaller("fullname", "identifier", null, RequestUserTypeCodeList.Caseworker)
            .Build();

        return Create(_testPerson, securityContext, _serviceProvider);
    }

    public void OnEventHandledFrom(StarApplication publisher, Func<Task> eventHandlerExecuted)
    {
        _serviceProvider.GetRequiredService<EventHandlerManager>().AddEventHandler(publisher, _application, eventHandlerExecuted);
    }

    public async Task<ReturnCode> RunBatchJob(Func<TBatchJobFacade, IBatchJob> body)
    {
        IBatchJob batchJob = body(_batchJobFacade);
        ReturnCode returnCode = await batchJob.Execute(ContainerEnvironmentBuilder);
        return returnCode;
    }

    protected abstract string GetConnectionString();
    public async Task ExecuteDbOperationAsync(Func<DbHelper, TestPerson, Task> func)
    {
        var dbHelper = new DbHelper(GetConnectionString());
        await func(dbHelper, _testPerson);
    }

    protected abstract IEnumerable<EventReceiverContainer?> EventReceiverContainers { get; }

    public async Task WaitForConsumedEventFrom(StarApplication publisherApplication, int timeoutInMilliseconds = 20_000)
    {
        IContainer? container = EventReceiverContainers
            .Where(x => x is not null)
            .SingleOrDefault(x => x!.PublisherApplication == publisherApplication);

        if (container is null)
        {
            throw new ArgumentException($"Cannot find event receiver for publisherapplication '{publisherApplication}' in {GetType().Name}. Make sure that the event receiver has been started.");
        }

        var waiter = new EventWaiter(_serviceProvider.GetRequiredService<ICorrelationIdCollector>(), _serviceProvider.GetRequiredService<ILogger<EventWaiter>>());
        await waiter.WaitForConsumedEvent(container, publisherApplication, timeoutInMilliseconds);
    }
}