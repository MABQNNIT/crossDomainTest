using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.Foundation.Framework.CodeListEnums;
using Star.Foundation.Framework.Cqs.BatchJob;
using Star.Foundation.Framework.Security;
using Star.Foundation.Security.Helpers;
using System;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Infrastructure.Helpers
{
    public abstract class TestContextBase<T, TBatchJobFacade>
        where T : IImpersonatedTestContext
        where TBatchJobFacade : IBatchJobFacade
    {
        protected ContainerEnvironmentBuilder ContainerEnvironmentBuilder { get; }
        private readonly ITestPerson _testPerson;
        private readonly StarApplication _application;
        private readonly TBatchJobFacade _batchJobFacade;
        private readonly IServiceProvider _serviceProvider;

        protected abstract T Create(ITestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider);

        protected TestContextBase(ITestPerson testPerson, StarApplication application, TBatchJobFacade batchJobFacade, IServiceProvider serviceProvider, ContainerEnvironmentBuilder containerEnvironmentBuilder)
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

        public async Task InvokeEventHandler(StarApplication publisher)
        {
            EventHandlerManager manager = _serviceProvider.GetRequiredService<EventHandlerManager>();
            await manager.InvokeEventHandler(publisher, _application);
        }

        public async Task<ReturnCode> RunBatchJob(Func<TBatchJobFacade, IBatchJob> body)
        {
            IBatchJob batchJob = body.Invoke(_batchJobFacade);
            ReturnCode returnCode = await batchJob.Execute();
            return returnCode;
        }

        protected abstract string GetConnectionString();
        public async Task ExecuteSql(Func<DbHelper, ITestPerson, Task> action)
        {
            var dbHelper = new DbHelper(GetConnectionString());
            await action(dbHelper, _testPerson);
        }
    }
}