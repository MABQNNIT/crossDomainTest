using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.CrossDomainTest.Infrastructure.Facades.Lss_ext;
using Star.CrossDomainTest.Infrastructure.Facades.Lss_ext.PageObjects;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.BuilderExtensions;
using Star.Foundation.WebApiCore.TestSuite.Attributes;
using Star.JobSearch.ClientApi.Shared;

namespace Star.CrossDomainTest.Tests.LSS;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
[Category("UiTest")]
public class LssTest : TestBase
{

    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    [Category("Miljoesikring")]
    public async Task LoginToJobnetClassic()
    {
        IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder();

        TestPersonBuilder builder = TestPersonBuilder.DataCatalog
            .GetDagpengeModtager()
            .WithDefaultCv();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            // Get browser context directly instead of using the page object pattern
            var playwright = await Playwright.CreateAsync();
            var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false // Better for debugging, set to true for CI pipeline
            });
            
            // Create a new context with video recording
            string outputFolder = $"videos/JobnetClassicLogin/";
            var context = await browser.NewContextAsync(new BrowserNewContextOptions
            {
                RecordVideoDir = outputFolder,
                IgnoreHTTPSErrors = true // Important for test environments
            });
            
            // Create a new page
            var page = await context.NewPageAsync();
            
            try
            {
                // Navigate to Jobnet Classic site - using the specific test environment URL
                await page.GotoAsync("https://jobt12.jobnettest.dk/CV");
                Console.WriteLine("Navigated to Jobnet Classic site");
                
                // Click the alternative login link
                await page.GetByRole(AriaRole.Link, new() { Name = "Har du ikke MitID? Gå til log" }).ClickAsync();
                
                // Fill in the username - using the specific test credentials
                await page.GetByRole(AriaRole.Textbox, new() { Name = "Indtast brugernavn" }).ClickAsync();
                await page.GetByRole(AriaRole.Textbox, new() { Name = "Indtast brugernavn" }).FillAsync("IngerbethCorynne");
                
                // Fill in the password
                await page.GetByRole(AriaRole.Textbox, new() { Name = "Indtast adgangskode" }).ClickAsync();
                await page.GetByRole(AriaRole.Textbox, new() { Name = "Indtast adgangskode" }).FillAsync("o7lsijwq");
                
                // Click the login button
                await page.GetByRole(AriaRole.Button, new() { Name = "Log ind" }).ClickAsync();
                
                // Wait for navigation to complete
                await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
                
                // Navigate to MyPage - as per the example test
                await page.GotoAsync("https://jobt12.jobnettest.dk/CV/Citizen/MyPage");
                
                // Close any popup window that might appear
                try
                {
                    await page.GetByRole(AriaRole.Button, new() { Name = "Luk vindue" }).ClickAsync();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"No popup window appeared or failed to close it: {ex.Message}");
                    // Continue the test even if there's no popup
                }
                
                // Verify we're on the MyPage - check for elements that would only appear when logged in
                bool isLoggedIn = await page.GetByRole(AriaRole.Link, new() { Name = "Log ud" }).IsVisibleAsync();
                
                Assert.That(isLoggedIn, Is.True, "Failed to log in to Jobnet Classic");
                
                Console.WriteLine("Successfully logged in to Jobnet Classic");
                
                // Take a screenshot for verification
                await page.ScreenshotAsync(new PageScreenshotOptions { 
                    Path = "jobnet_classic_logged_in.png" 
                });
                
                // Optional: Log out to complete the test cycle
                await page.GetByRole(AriaRole.Link, new() { Name = "Log ud" }).ClickAsync();
                await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Test failed: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
                
                // Take a screenshot on failure to help with debugging
                await page.ScreenshotAsync(new PageScreenshotOptions { 
                    Path = "jobnet_classic_login_failure.png" 
                });
                
                throw; // Re-throw to fail the test
            }
            finally
            {
                // Clean up resources
                await page.CloseAsync();
                await context.CloseAsync();
                await browser.CloseAsync();
                await playwright.DisposeAsync();
            }
        }
    }
    
    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    [Category("Miljoesikring")]
    public async Task EnrollCitizen()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.Create();
        var cprs = CrossDomainConfigurationExtensions.GetTestCprNumbers();
        TestPersonBuilder builder = TestPersonBuilder.CreateFromCpr(cprs.First());

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            LssTestContext context = await executor.CreateLssContext();
            FrontPage frontPage = await context.GotoFrontPage();

            StatusPage statusPage = await frontPage.LookupPerson();

            EnrollPage enrollPage = await statusPage.GoToEnroll();

            await enrollPage.Enroll(ClientCategoryTypeCodeList.Kontanthjaelpsmodtager);

            var result = await executor.InVisiteringOgStatus().AsStar().Call(x => x.Enrollment.V1.GetEnrollments());

            result.ReturnValue.Enrollments.Last().ClientCategoryTypeId.Should().Be(VisiteringOgStatus.ClientApi.Shared.ClientCategoryTypeCodeList.Kontanthjaelpsmodtager);
        }
    }

    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    public async Task EventTest()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.Create()
            .WithBorgerkommunikation()
            .WithJobSearch();

        TestPersonBuilder builder = TestPersonBuilder.DataCatalog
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

        TestPersonBuilder builder = TestPersonBuilder.DataCatalog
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

        TestPersonBuilder builder = TestPersonBuilder.DataCatalog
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
        return ContainerEnvironmentBuilderFactory.Create()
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