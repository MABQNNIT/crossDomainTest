using FluentAssertions;
using Star.CrossDomainTest.Infrastructure.Facades.Lss;
using Star.CrossDomainTest.Infrastructure.Facades.Lss.PageObjects;
using Star.JobSearch.ClientApi.Shared;

namespace Star.CrossDomainTest.Tests;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
[Category("UiTest")]
public class LssTest
{
    [Test]
    public async Task TestLss()
    {
        IContainerEnvironmentBuilder environment = GetEnvironment();

        TestPersonBuilder builder = TestPersonBuilder.DataCatalog
            .GetDagpengeModtager(environment)
            .InBorgerkommunikation(x => x.WithAuthorityJobCenter("75100", "JobCenter75100").WithAuthorityJobCenter("75101", "JobCenter75101"))
            .InEksterneData(x => x.WithJobCenterInformation("Jobcenter Aarhus", 75100).WithJobCenterInformation("Jobcenter København", 10100))
            .WithCv();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
        {
            await executor.InJobSearch().AsCitizen().Call(x => x.Cv.V3.CreateDriversLicense(x => x.DriverLicenseType = DriverLicenseTypeCodeList.AM));

            LssTestContext context = await executor.CreateLssContext();
            FrontPage frontPage = await context.GotoFrontPage();
            StatusPage statusPage = await frontPage.SearchPerson();
            CvPage cvPage = await statusPage.VisCv();

            string? cpr = await cvPage.GetTextByTestId("CurrentClientCpr");
            string? name = await cvPage.GetTextByTestId("CurrentClientName");
            string? address = await cvPage.GetTextByTestId("Address");
            string? driversLicence = await cvPage.GetTextByTestId("DriversLicenseType");
            string? jobcenterCode = await cvPage.GetTextByTestId("JobcenterId");

            Assert.AreEqual(executor.TestPerson.CivilRegistrationIdentifier, cpr);
            Assert.AreEqual("Entesar Vicento Friis-Scheel", name);
            address.Should().Contain("Købmagergade 52A");
            driversLicence.Should().Be("Stor knallert (AM)");
            jobcenterCode.Should().Be("10100");
        }
    }

    [Test]
    public async Task TestLssNegative()
    {
        IContainerEnvironmentBuilder environment = GetEnvironment();

        TestPersonBuilder builder = TestPersonBuilder.DataCatalog
            .GetDagpengeModtager(environment)
            .InBorgerkommunikation(x => x.WithAuthorityJobCenter("75100", "JobCenter75100").WithAuthorityJobCenter("75101", "JobCenter75101"))
            .InEksterneData(x => x.WithJobCenterInformation("Jobcenter Aarhus", 75100).WithJobCenterInformation("Jobcenter København", 10100));

        await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
        {
            LssTestContext context = await executor.CreateLssContext();
            FrontPage frontPage = await context.GotoFrontPage();
            StatusPage statusPage = await frontPage.SearchPerson();
            CvPage cvPage = await statusPage.VisCv();

            string? cpr = await cvPage.GetTextByTestId("CurrentClientCpr");
            string? name = await cvPage.GetTextByTestId("CurrentClientName");
            string? address = await cvPage.GetTextByTestId("Address");
            string? driversLicence = await cvPage.GetTextByTestId("DriversLicenseType");
            string? jobcenterCode = await cvPage.GetTextByTestId("JobcenterId");

            Assert.AreEqual(executor.TestPerson.CivilRegistrationIdentifier, cpr);
            Assert.AreEqual("Entesar Vicento Friis-Scheel", name);
            address.Should().Contain("Købmagergade 52A");
            driversLicence.Should().Be("Stor knallert (AM)");
            jobcenterCode.Should().Be("10100");
        }
    }



    [Test]
    public async Task TestLss2()
    {
        IContainerEnvironmentBuilder environment = GetEnvironment();

        TestPersonBuilder builder = TestPersonBuilder.DataCatalog
            .GetDagpengeModtager(environment)
            .InBorgerkommunikation(x => x.WithAuthorityJobCenter("75100", "JobCenter75100").WithAuthorityJobCenter("75101", "JobCenter75101"))
            .InEksterneData(x => x.WithJobCenterInformation("Jobcenter Aarhus", 75100).WithJobCenterInformation("Jobcenter København", 10100))
            .WithCv();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
        {
            var cv = await executor.InJobSearch().AsCitizen().Call(x => x.Cv.V3.GetCv());
            cv.ReturnValue.CvProfile.JobcenterInfo.JobcenterId.Should().Be(10100);

            LssTestContext context = await executor.CreateLssContext();
            FrontPage frontPage = await context.GotoFrontPage();
            StatusPage statusPage = await frontPage.SearchPerson();
            JobcenterTilknytningPage page = await statusPage.RedigerJobcentertilknytning();

            var statusPage2 = await page.SkiftJobcenter("75100");
            string html = await statusPage2.GetHtml();
            html.Should().Contain($"Jobcentertilknytningen for borgeren med CPR-nr. {executor.TestPerson.CivilRegistrationIdentifier} blev redigeret.");

            // TODO: Vent på events
            await Task.Delay(2000);

            var cvAfter = await executor.InJobSearch().AsCitizen().Call(x => x.Cv.V3.GetCv());
            cvAfter.ReturnValue.CvProfile.JobcenterInfo.JobcenterId.Should().Be(75100);
        }
    }

    private static IContainerEnvironmentBuilder GetEnvironment()
    {
        return ContainerEnvironmentBuilderFactory.Create()
            .WithRabbitMq()
            .WithProfileData()
            .WithStagingDwh()
            .WithMockServerDfdg(scriptSubFolder: "Simple1")
            .WithMockServerJobnet(scriptSubFolder: "Simple1")
            .WithMockServerLegacy(scriptSubFolder: "Simple1")
            .WithJobSearchDb().WithJobSearchWebApi()
            .WithJobSearchEventReceiver(StarApplication.Borgerkommunikation)
            .WithBorgerkommunikationDb().WithBorgerkommunikationWebApi()
            .WithBorgerindsatsDb().WithBorgerindsatsWebApi()
            .WithEksterneDataDb().WithEksterneDataWebApi()
            .WithVisiteringOgStatusDb().WithVisiteringOgStatusWebApi()
            .WithKontaktforloebDb().WithKontaktforloebWebApi()
            .WithVirksomhedsIndsatsDb().WithVirksomhedsIndsatsWebApi()
            .WithYdelsesudstillingDb().WithYdelsesudstillingWebApi()
            .WithLss()
            .Build();
    }
}