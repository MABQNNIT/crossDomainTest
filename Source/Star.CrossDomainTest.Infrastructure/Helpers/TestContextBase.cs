using DotNet.Testcontainers.Containers;
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;
using Star.Foundation.Framework.CodeListEnums;
using Star.Foundation.Framework.Cqs.BatchJob;
using Star.Foundation.Framework.Security;
using Star.Foundation.Security.Helpers;
using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

public abstract class TestContextBase<T, TBatchJobFacade>
    where T : IImpersonatedTestContext
    where TBatchJobFacade : IBatchJobFacade
{
    protected ContainerEnvironmentBuilder ContainerEnvironmentBuilder { get; }
    protected ContainerEnvironment ContainerEnvironment { get; }
    private readonly ITestPerson _testPerson;
    private readonly StarApplication _application;
    private readonly TBatchJobFacade _batchJobFacade;
    private readonly IServiceProvider _serviceProvider;

    protected abstract T Create(ITestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider);

    protected TestContextBase(ITestPerson testPerson, StarApplication application, TBatchJobFacade batchJobFacade, IServiceProvider serviceProvider, ContainerEnvironmentBuilder containerEnvironmentBuilder, ContainerEnvironment containerEnvironment)
    {
        ContainerEnvironmentBuilder = containerEnvironmentBuilder;
        ContainerEnvironment = containerEnvironment;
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
    public async Task ExecuteDbOperationAsync(Func<DbHelper, ITestPerson, Task> func)
    {
        var dbHelper = new DbHelper(GetConnectionString());
        await func(dbHelper, _testPerson);
    }

    //private static readonly Regex EventFinishPattern = new(@"^\s*Finish consuming.*from\s(\S+)$", RegexOptions.Compiled);
    protected abstract EventConsumerDockerComponent? GetEventReceiverComponent { get; }
    public async Task WaitForConsumedEvent(StarApplication publisherApplication, int timeoutInMilliseconds = 10_000)
    {
        if (GetEventReceiverComponent is null)
        {
            throw new NotSupportedException("EventReceiver is not defined for this component");
        }

        IContainer container = ContainerEnvironment!.Containers
            .Single(x => x.Container.Name == $"/{GetEventReceiverComponent.Name}")
            .Container;

        DateTime expiryTime = DateTime.Now.AddMilliseconds(timeoutInMilliseconds);

        bool isComplete = false;
        do
        {
            if (DateTime.Now > expiryTime)
            {
                string message = $"{GetEventReceiverComponent.Name} did not receive an event within the specified timeout of '{timeoutInMilliseconds}' milliseconds";
                throw new TimeoutException(message);
            }
            await Task.Delay(100);
            var (stdout, _) = await container.GetLogsAsync(timestampsEnabled: false).ConfigureAwait(false);
            Regex EventFinishPattern = new(@"^\s*Finish consuming.*from\s(\S+)$", RegexOptions.Compiled);
            Match match = EventFinishPattern.Match(stdout);
            if (match.Success && match.Groups[1].Value == publisherApplication.ToString())
            {
                isComplete = true;
            }
        }
        while (!isComplete);
    }
}