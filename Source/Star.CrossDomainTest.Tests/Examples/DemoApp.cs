using FluentAssertions;
using Star.CrossDomainTest.Infrastructure.Facades.Lss;
using Star.CrossDomainTest.Infrastructure.Facades.Lss.PageObjects;
using Star.EksternKommunikation.Events.Security.V1;
using Star.Foundation.EventCore;
using Star.JobSearch.ClientApi.V1.CodeLists;

namespace Star.CrossDomainTest.Tests.Examples;

public class DemoApp
{
    // - This test is purely for technical demonstration of various features.
    // - Look around in the test suite to discover how the features are used in real business scenarios
    // - Each feature is encapsulated in a method which contains further description
    // - Below is only to DEMO features - not to be a reference of recommended test-practice.
    // - This demo all is not covering all features.
    // - See wiki for more: https://starwiki.atlassian.net/wiki/spaces/MOI/pages/4031283747/Vejledning+i+teknisk+brug+af+Tv+rg+ende+Test+rammev+rk
    [Test]
    public async Task Example1()
    {
        // First: specify domain(s) and components that the test need.
        IContainerEnvironmentBuilder environment = MyEnvironmentCreator();

        // Second: define the test person you need.
        // The framework natively supports use of one person as 95% of all business is centric around single persons.
        // Other use cases might require adds of features
        TestPersonBuilder builder = MyTestPersonBuilder(doReturnPerson: true, environment);

        // Create environment with above data and wait for it to be ready. The TestExecutor will manage the execution.
        await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
        {
            await CallDfdgWebService(executor);

            await ManualInsertEventsIntoEventBroker(executor);
            await RunBatchJob(executor);
            await LogFileInspection(environment);
            await ExecuteSql(executor);
            await VerifyIndirectCallsToCustomMock(executor, environment);
        }
    }

    [Test, Ignore("Test does only show syntax for now")]
    public async Task Example2_GuiVerifyCprShownInLss()
    {
        IContainerEnvironmentBuilder environment = MyEnvironmentCreator();
        TestPersonBuilder builder = MyTestPersonBuilder(doReturnPerson: true, environment);

        await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
        {
            await VerifyCprShownInLssIsCorrect(executor);
        }
    }

    private async Task VerifyIndirectCallsToCustomMock(TestExecutor executor, IContainerEnvironmentBuilder environment)
    {
        await executor
            .InCustomMockServer(environment.Dawa!) // Specify which mock server you want to inspect (you might have many in your test)
            .Verify(apiResponse =>
            {
                //Make your assertion. You have access to several details in the requests property. In this demo we never actually call the wiremock, but that is done in the real tests.
                apiResponse.Requests.Count.Should().Be(0);
            });
    }

    private async Task LogFileInspection(IContainerEnvironmentBuilder environment)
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
        IBatchJobResult result = await executor.InEksterneData().RunBatchJob(x => x.EventPublisherWithBorgerstamdataOpdateretEventV2);

        //There might be events fires by the batch job to the event broker. Lets wait for them to be processed
        await AwaitAllEventsRecursively(result);
    }

    private async Task AwaitAllEventsRecursively(IActionCompletedResult result)
    {
        //It is important to wait for all events (recursively) to be processed.
        //If no one subscribes to the event an exception is thrown
        await result.WaitForAllEventsToComplete();
    }

    private async Task ManualInsertEventsIntoEventBroker(TestExecutor executor)
    {
        IEvent evt = new BrugerOpdateretEvent()
        {
            ClientSystemTypeId = 2,
            Displayname = "whatever",
            Key = "anything",
            Organisations = new List<Organisation>(0)
        };
        //Publish the event in the event broker.
        //Remember to ensure that an event subscriber that listens to the event is started.
        //Otherwise the event will be lost in RabbitMq.
            IActionCompletedResult result = await executor.InEventBroker().PublishEvent(evt);

            //Wait for the event to be processed by the consumer
            await AwaitAllEventsRecursively(result);
    }

    /// <param name="doReturnPerson">This argument is only to demonstrate that the TestPersonBuilder can also execute test cases with no persons involved</param>
    /// <param name="builder">Environment builder</param>
    private TestPersonBuilder MyTestPersonBuilder(bool doReturnPerson, IContainerEnvironmentBuilder builder)
    {
        if (doReturnPerson)
        {
            return
                //Here we take a starting point in one of the predefined persona. The framework will populate
                //the person to all components in the environment and assign him a fictive cpr number. 
                //That is typically sufficient for a test case...
                TestPersonBuilder.DataCatalog.GetDagpengeModtager(builder)
                //...but in case you need more specific setup you can optionally specify
                //test person further. Let's give him a default CV
                .WithCv();
        }
        else
        {
            //No test person is defined in this example. 
            return TestPersonBuilder.NoTestPerson();
        }
    }

    private async Task ExecuteSql(TestExecutor executor)
    {
        //Specify in which database you want to use SQL
        await executor.InJobSearch().ExecuteDbOperationAsync(async (helper, person) =>
        {
            await helper.ExecuteSqlCommandAsync(async command =>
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

        Assert.AreNotEqual(0, result1.ReturnValue.Count);
        await AwaitAllEventsRecursively(result1);

        // If you expect an error to occur you can use this syntax
        await executor
            .InJobSearch()
            .AsCitizen()
            .ExpectErrorCode(2002, x => x.CvWorkflow.V1.UpdateCvStatus());
    }

    private async Task VerifyCprShownInLssIsCorrect(TestExecutor executor)
    {
        LssTestContext context = await executor.CreateLssContext();
        FrontPage frontPage = await context.GotoFrontPage();
        StatusPage statusPage = await frontPage.SearchPerson();
        CvPage cvPage = await statusPage.VisCv();

        string cpr = await cvPage.ReadCprNumber();
        Assert.AreEqual(executor.TestPerson.CivilRegistrationIdentifier, cpr);
    }

    private static IContainerEnvironmentBuilder MyEnvironmentCreator()
    {
        /*WARNING: the order in which you add the builder components does matter.
         To ease the coding of the framework, the builder pattern does not "guide" the developer to a correct order :-(
        Prefer this order: 
        - MockServers
        - Other infrastructure (RabbitMq, Redis)
        - Databases (ProfileData, Domain-databases, IAM)
        - Event Receivers
        - WebApis, WebApps, BFF
        - (Batch Jobs?)
        */
        return ContainerEnvironmentBuilderFactory
            .Create()
            .WithProfileData()
            .WithRabbitMq()
            //.WithLss()
            .WithMockServerDawa(scriptSubFolder: "Simple1") //.\crossDomainTest\Source\Star.CrossDomainTest.Tests\Mappings\Dawa\Simple1\.
                                           // mapping.json points to request and response template (See schema documentation for wiremock here: https://wiremock.org/docs/)
                                           // response files are defined as exact content of the returning service. PREFER: making simple and generic wiremock files that can me reused across multiple tests
                                           // TODO: HOW TO RECORD
            .WithStagingDwh()
            .WithJobSearchDb().WithJobSearchWebApi().WithJobSearchEventReceiver(StarApplication.Borgerindsats) //One by one you build you desired
                                                     //environment from the components in the builder. There are many components so to improve performance, only pick what you need - but don't be afraid to build what is required.
            .Build();
    }
}
