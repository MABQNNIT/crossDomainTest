using Star.CrossDomainTest.Common;
using Star.CrossDomainTest.Common.Helpers.Container;
using Star.CrossDomainTest.Common.Helpers.Container.BuilderExtensions;
using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.CrossDomainTest.Infrastructure.Facades.Lss_ext;
using Star.CrossDomainTest.Infrastructure.Facades.Lss_ext.PageObjects;
using Star.Foundation.WebApiCore.TestSuite.Attributes;
using Star.JobSearch.CodeLists;
using System.Security.Cryptography.X509Certificates;

namespace Star.CrossDomainTest.Tests.LSS;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
[Category("UiTest")]
public class LssTest : TestBase
{
    /// <summary>
    /// TEK-4323
    /// </summary>
    /// <returns></returns>
    /// 
    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    [Category("Miljoesikring")]
    public async Task CompleteEnrollmentAndCvFlow()
    {
        using (var store = new X509Store(StoreName.My, StoreLocation.LocalMachine))
        {
            store.Open(OpenFlags.ReadOnly);

            var certs = store.Certificates
                .Find(X509FindType.FindBySubjectName, "UI:DK-O:G:943CDD6F-374F-413D-AF54-6E677AB0F439", false);

            if (certs.Count == 0)
            {
                throw new Exception($"Certificate '{""}' not found.");
            }

            var cert = certs[0];
        }


        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog.GetDagpengeModtager();
        await using (TestExecutor executor = await TestExecutor.CreateForMiljoesikring(builder))
        {



            LssTestContext context = await executor.CreateLssContext();

            // Step 1: Navigate to LSS front page (handles certificate login)
            FrontPage frontPage = await context.GotoFrontPage();

            // Step 2: Search for the test person
            StatusPage statusPage = await frontPage.LookupPerson();

            // Step 3: Navigate to enrollment page
            EnrollPage enrollPage = await statusPage.GoToEnroll();

            // Step 4: Enroll citizen with specific settings
            // 1 = Dagpengemodtager, 0 = Fuldt ledig
            statusPage = await enrollPage.EnrollWithUnemploymentDegree(
                ClientCategoryTypeCodeList.Dagpengemodtager, // This maps to value 1 in the dropdown
                0 // Fuldt ledig
            );

            // Step 5: Verify citizen is enrolled
            bool isEnrolled = await statusPage.VerifyEnrollmentStatus();
            Assert.That(isEnrolled, Is.True, "Citizen should be enrolled");

            // Step 6: Navigate to cancel enrollment page
            CancelEnrollmentPage cancelPage = await statusPage.GoToCancelEnrollment();

            // Step 7: Cancel enrollment (1 = "I arbejde")
            statusPage = await cancelPage.CancelEnrollment(1);

            // Step 8: Verify citizen is no longer enrolled (we're already on StatusPage)
            bool isStillEnrolled = await statusPage.VerifyEnrollmentStatus();

            // Step 10: Navigate to CV page and verify it exists
            await statusPage.VisCv();

            Assert.That(isStillEnrolled, Is.False, "Citizen should not be enrolled after cancellation");
        }
    }

    /// <summary>
    /// TEK-4223
    /// </summary>
    /// <returns></returns  >
    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    [Category("Miljoesikring")]
    public async Task LoginToLssWithCertificateAndSearchPersons()
    {
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.CreateForMiljoesikring(builder))
        {
            // Use the existing LSS context creation which handles certificate authentication
            LssTestContext context = await executor.CreateLssContext();

            // Step 1: Navigate to LSS front page (this handles login automatically)
            FrontPage frontPage = await context.GotoFrontPage();

            // Step 2: Navigate to Advanced Person Search
            AdvancedPersonSearchPage searchPage = await frontPage.GotoAdvancedPersonSearchPage();

            // Step 3: Perform search by jobcenter
            SearchResultsPage resultsPage = await searchPage.SearchByJobcenter("København (10100)");

            // Step 4: Verify results
            int cprCount = await resultsPage.GetCprCount();
            Assert.That(cprCount, Is.GreaterThan(0), "Should find CPR numbers in search results");
        }
    }

    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    public async Task EventTest()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty()
            .WithBorgerkommunikation()
            .WithJobSearch();

        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog
            .GetDagpengeModtager()
            .WithDefaultCv();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            var cv = await executor.InJobSearch().AsStar().Call(x => x.Cv.V3.GetCv());
            cv.ReturnValue.CvProfile.JobcenterInfo.JobcenterId.Should().Be(10100);

            await executor.InBorgerkommunikation().AsStar().Call(x => x.Jobcentertilknytning.V1.UpdateJobcentertilknytning(x => x.JobcenterKode = 75100));

            var cvAfter = await executor.InJobSearch().AsStar().Call(x => x.Cv.V3.GetCv());

            cvAfter.ReturnValue.CvProfile.JobcenterInfo.JobcenterId.Should().Be(75100);
        }
    }

    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    [Ignore("Kan ikke køre i pipeline endnu")]
    public async Task TestLss()
    {
        IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder();

        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog
            .GetDagpengeModtager()
            .WithDefaultCv();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            await executor.InJobSearch().AsCitizen().Call(x => x.Cv.V3.CreateDriversLicense(x => x.DriverLicenseType = DriverLicenseTypeCodeList.AM));

            LssTestContext context = await executor.CreateLssContext();
            FrontPage frontPage = await context.GotoFrontPage();
            StatusPage statusPage = await frontPage.LookupPerson();
            CvPage cvPage = await statusPage.VisCv();

            string cpr = await cvPage.ReadCprNumber();
            string name = await cvPage.ReadName();
            string address = await cvPage.ReadAddress();
            string driversLicense = await cvPage.ReadDriversLicenseType();
            string jobCenterCode = await cvPage.ReadJobcenterId();

            Assert.That(executor.TestPerson.CivilRegistrationIdentifier, Is.EqualTo(cpr));
            Assert.That("Entesar Vicento Friis-Scheel", Is.EqualTo(name));
            address.Should().Contain("Købmagergade 52A");
            driversLicense.Should().Be("Stor knallert (AM)");
            jobCenterCode.Should().Be("10100");
        }
    }

    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    [Ignore("Kan ikke køre i pipeline endnu")]
    public async Task UpdateJobcentertilknytningViaLss()
    {
        IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder();

        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog
            .GetDagpengeModtager()
            .WithDefaultCv();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            var cv = await executor.InJobSearch().AsCitizen().Call(x => x.Cv.V3.GetCv());
            cv.ReturnValue.CvProfile.JobcenterInfo.JobcenterId.Should().Be(10100);

            LssTestContext context = await executor.CreateLssContext();
            FrontPage frontPage = await context.GotoFrontPage();
            StatusPage statusPage = await frontPage.LookupPerson();

            JobcenterTilknytningPage page = await statusPage.RedigerJobcentertilknytning();
            StatusPage statusPage2 = await page.SkiftJobcenter("75100");

            string html = await statusPage2.GetHtml();
            html.Should().Contain($"Jobcentertilknytningen for borgeren med CPR-nr. {executor.TestPerson.CivilRegistrationIdentifier} blev redigeret.");

            var cvAfter = await executor.InJobSearch().AsCitizen().Call(x => x.Cv.V3.GetCv());
            cvAfter.ReturnValue.CvProfile.JobcenterInfo.JobcenterId.Should().Be(75100);
        }
    }

    private static IContainerEnvironmentBuilder GetEnvironmentBuilder()
    {
        return ContainerEnvironmentBuilderFactory.CreateEmpty()
            .WithMockServerDfdg(scriptSubFolder: "Simple1")
            .WithMockServerJobnet(scriptSubFolder: "Simple1")
            .WithMockServerLegacy(scriptSubFolder: "Simple1")
            .WithBorgerkommunikation()
            .WithBorgerindsats()
            .WithEksterneData()
            .WithEksternKommunikation()
            .WithVisiteringOgStatus()
            .WithKontaktforloeb()
            .WithVirksomhedsindsats()
            .WithYdelsesudstilling()
            .WithJobSearch()
            .WithLss();
    }
}
