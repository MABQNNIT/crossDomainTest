using Microsoft.Extensions.DependencyInjection;
using Star.Borgerkommunikation.CodeLists;
using Star.CrossDomainTest.Common;
using Star.CrossDomainTest.Common.Helpers.Container;
using Star.CrossDomainTest.Common.Helpers.Container.BuilderExtensions;
using Star.CrossDomainTest.Common.Helpers.Interfaces;
using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.CrossDomainTest.Infrastructure.Facades.Lss_ext;
using Star.CrossDomainTest.Infrastructure.Facades.Lss_ext.PageObjects;
using Star.EksternKommunikation.Events.Security.V1;
using Star.Foundation.EventCore;
using Star.Foundation.WebApiCore.TestSuite.Attributes;
using Star.JobSearch.ClientApi.V1.CodeLists;
using Star.JobSearch.ClientApi.V3.Cv;
using static Star.CrossDomainTest.Infrastructure.Facades.EksterneData_ext.EksterneDataTestContext;

namespace Star.CrossDomainTest.Tests.Examples;

public class DemoApp : TestBase
{
    // - This test is purely for technical demonstration of various features.
    // - Look around in the test suite to discover how the features are used in real business scenarios
    // - Each feature is encapsulated in a method which contains further description
    // - Below is only to DEMO features - not to be a reference of recommended test-practice.
    // - This demo all is not covering all features.
    // - See wiki for more: https://starwiki.atlassian.net/wiki/spaces/MOI/pages/4031283747/Vejledning+i+teknisk+brug+af+Tv+rg+ende+Test+rammev+rk
    [Test, Owner(Team.Faellesteknisk)]
    [JiraIssue("TODO")]
    [Epic("123.4")]
    [TestCaseNumber(12345)]
    [Bug(12345)]
    public async Task Example1()
    {
        // First: specify domain(s) and components that the test need.
        IContainerEnvironmentBuilder environmentBuilder = MyEnvironmentBuilder();

        // Second: define the test person you need.
        // The framework natively supports use of one person as 95% of all business is centric around single persons.
        // Other use cases might require adds of features
        ICrossDomainTestPersonBuilder builder = MyTestPersonBuilder(doReturnPerson: true);

        // Create environment with above data and wait for it to be ready. The TestExecutor will manage the execution.
        await using TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder);

        await CallDfdgWebService(executor);

        await ManualInsertEventsIntoEventBroker(executor);
        await RunBatchJob(executor);
        await LogFileInspection(executor);
        await ExecuteSql(executor);
        await VerifyIndirectCallsToCustomMock(executor);
    }

    [Test, Owner(Team.Faellesteknisk), Ignore("Test does only show syntax for now")]
    public async Task Example2_GuiVerifyCprShownInLss()
    {
        IContainerEnvironmentBuilder environmentBuilder = MyEnvironmentBuilder();
        ICrossDomainTestPersonBuilder builder = MyTestPersonBuilder(doReturnPerson: true);

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            await VerifyCprShownInLssIsCorrect(executor);
        }
    }

    /// <summary>
    /// This test shows how to stop and restart containers in the test environment. This is ONLY intented for corner case scenarios.
    /// </summary>
    [Test, Owner(Team.Faellesteknisk)]
    [JiraIssue("TODO")]
    public async Task Example3_StopAndRestartContainers()
    {
        throw new NotSupportedException("No support for stopping services anymore");
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty()
            .WithJobSearch()
            .WithEksterneData()
            .WithBorgerkommunikation();

        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog.GetDagpengeModtager().WithDefaultCv();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            // Stop EventReceiver i JobSearch, der lytter på events fra Borgerkommunikation
            //await executor.Environment.JobSearch.BorgerKommunikationEventReceiver!.StopAsync();
            await executor.InEksterneData().ExecuteDbOperationInStagingAsync((db, testPerson) => InsertBorgerstamdataOpdateretEventData("Gærtorvet", "1", "1799", "København", db, testPerson));

            // Sæt monitorering af events op
            IEventMonitor eventMonitor = executor.ServiceProvider.GetRequiredService<IEventMonitor>();
            IEventMonitorScope scope = await eventMonitor.StartScope(executor.Environment);

            // Afvikl batchjob
            await executor.InEksterneData().RunBatchJob(x => x.EventPublisherWithBorgerstamdataOpdateretEventV2, waitForEventsToComplete: true);

            // Verificér at adressen er uændret
            var cvAfterUpdate = await executor.InJobSearch().AsStar().Call(x => x.Cv.V3.GetCv());
            VerifyAddress(cvAfterUpdate.ReturnValue, "Købmagergade");

            // Genstart EventReceiver og vent på afledte events
            //await executor.Environment.JobSearch.BorgerKommunikationEventReceiver!.StartAsync();
            await scope.WaitForAllEventsToComplete();

            // Verificér at adressen er nu opdateret efter EventReceiveren har processeret eventet
            var cvAfterUpdate2 = await executor.InJobSearch().AsStar().Call(x => x.Cv.V3.GetCv());
            VerifyAddress(cvAfterUpdate2.ReturnValue, "Gærtorvet");
        }
        static void VerifyAddress(GetCvResponseDto cv, string streetName)
        {
            PersonAddressDto actual = cv.CvProfile.AddressContactInfo;
            actual.StreetName.Should().Be(streetName);
        }
    }

    private Task VerifyIndirectCallsToCustomMock(TestExecutor executor)
    {
        return executor
            .InCustomMockServer(executor.Environment.Dawa!) // Specify which mock server you want to inspect (you might have many in your test)
            .Verify(apiResponse =>
            {
                //Make your assertion. You have access to several details in the requests property. In this demo we never actually call the wiremock, but that is done in the real tests.
                apiResponse.Requests.Count.Should().Be(0);
            });
    }

    private async Task LogFileInspection(TestExecutor environment)
    {
        //NOTE: only modernized application which Serilog is support for log inspection for now.

        ////Strongly typed inspection
        //var logLinesFromEventReceiver = await environment.JobSearch.BorgerIndsatsEventReceiver!.LogFileReader.ReadLogLines<LogEntry>();
        //Assert.AreNotEqual(0, logLinesFromEventReceiver.Count());

        ////Weakly typed inspection
        //var weaklyTypedLogLinesFromApi = await environment.JobSearch.WebApi!.LogFileReader.ReadLogLines();
        //Assert.True(weaklyTypedLogLinesFromApi.Any(line => line.Contains("a")));
    }

    private async Task RunBatchJob(TestExecutor executor)
    {
        //To start a batch job, you'll use this syntax.
        //The framework will implicit ensure that a failing batchjob throws an exception.
        //There might be events fired by the batch job to the event broker. The batchjob result will not be returned until all events have been processed
        IBatchJobResult result = await executor.InEksterneData().RunBatchJob(x => x.EventPublisherWithBorgerstamdataOpdateretEventV2);
    }

    private async Task ManualInsertEventsIntoEventBroker(TestExecutor executor)
    {
        IEvent evt = new BrugerOpdateretEvent()
        {
            ClientSystemTypeId = 2,
            Displayname = "whatever",
            Key = "anything",
            Organisations = new List<Organisation>(0),
            Active = true,
            IsOrganisationCertificate = false,
        };

        //Publish the event in the event broker.
        //Remember to ensure that an event subscriber that listens to the event is started.
        //Otherwise the event will be lost in RabbitMq.
        _ = await executor.InEventBroker().PublishEvent(evt);
    }

    /// <param name="doReturnPerson">This argument is only to demonstrate that the TestPersonBuilder can also execute test cases with no persons involved</param>
    private ICrossDomainTestPersonBuilder MyTestPersonBuilder(bool doReturnPerson)
    {
        if (doReturnPerson)
        {
            return
                //Here we take a starting point in one of the predefined persona. The framework will populate
                //the person to all components in the environment and assign him a fictive cpr number. 
                //That is typically sufficient for a test case...
                CrossDomainTestPersonBuilder.DataCatalog.GetDagpengeModtager()
                    .InBorgerkommunikation(x => x.WithMasterData(PersonCivilRegistrationStatusTypeCodeList.AendretPersonnummer))
                //...but in case you need more specific setup you can optionally specify
                //test person further. Let's give him a default CV
                .WithDefaultCv();
        }
        else
        {
            //No test person is defined in this example. 
            return CrossDomainTestPersonBuilder.NoTestPerson();
        }
    }

    private Task ExecuteSql(TestExecutor executor)
    {
        //Specify in which database you want to use SQL
        return executor.InJobSearch().ExecuteDbOperationAsync((helper, person) =>
        {
            return helper.ExecuteSqlCommandAsync(async command =>
            {
                //Execute a query against the database. You can read (eg. for verification) or insert data if you like.
                //WARNING: Typically you only want to insert data via SQL in very rare and specific cases. Normally you want to use either predefined builders or web service interaction to insert data
                command.CommandText = $"SELECT 1 --You have access to information of the testperson here: {person.JobCenter}.";
                await command.ExecuteNonQueryAsync();
            });
        });
    }

    private async Task CallDfdgWebService(TestExecutor executor)
    {
        // Call API and wait for the call to complete. If the domain fires an event to the eventbroker, remember to wait for those events to be processed - it that is important in your testcase
        IServiceCallResult<ICollection<CodeListDto>> result1 = await executor
                   .InJobSearch() //Select the business-domain API - this must match the domain(s) available in the environment you have setup.
                   .AsStar() // Impersonate STAR as the calling organization
                   .Call(x => x.CodeLists.V1
                       .GetCodeLists()); //Select the exact web service method to call and verify return code indicates success

        Assert.That(0, Is.Not.EqualTo(result1.ReturnValue.Count));

        // If you expect an error to occur you can use this syntax
        await executor
            .InJobSearch()
            .AsCitizen(StarApplication.JobSearch)
            .ExpectErrorCode(2002, x => x.CvWorkflow.V1.UpdateCvStatus());
    }

    private async Task VerifyCprShownInLssIsCorrect(TestExecutor executor)
    {
        LssTestContext context = await executor.CreateLssContext();
        FrontPage frontPage = await context.GotoFrontPage();
        StatusPage statusPage = await frontPage.LookupPerson();
        CvPage cvPage = await statusPage.VisCv();

        string cpr = await cvPage.ReadCprNumber();
        Assert.That(executor.TestPerson.CivilRegistrationIdentifier, Is.EqualTo(cpr));
    }

    private static IContainerEnvironmentBuilder MyEnvironmentBuilder()
    {
        return ContainerEnvironmentBuilderFactory
            .CreateEmpty()
            .WithJobSearch()
            //.WithLss()
            .WithMockServerDawa(scriptSubFolder: "Simple1") //.\crossDomainTest\Source\Star.CrossDomainTest.Tests\Mappings\Dawa\Simple1\.
                                                            // mapping.json points to request and response template (See schema documentation for wiremock here: https://wiremock.org/docs/)
                                                            // response files are defined as exact content of the returning service. PREFER: making simple and generic wiremock files that can me reused across multiple tests
                                                            // TODO: HOW TO RECORD
                                                            //environment from the components in the builder. There are many components so to improve performance, only pick what you need - but don't be afraid to build what is required.
            .WithEksterneData();
    }
}
