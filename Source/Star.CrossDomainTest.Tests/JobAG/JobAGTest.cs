using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.CrossDomainTest.Infrastructure.Facades.JobAG_ext;
using Star.CrossDomainTest.Infrastructure.Facades.JobAG_ext.PageObjects;
using Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.WebApiCore.TestSuite.Attributes;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Tests.JobAG;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
[Category("UiTest")]
public class JobAGTest : TestBase
{
    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    [Category("Miljoesikring")]
    [Ignore("Fungerar fint på t14 men ikke andre t-miljøer")]
    public async Task VerifyJobAGLoppginWithNemLogIn()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.Create();
        ITestPersonBuilder builder = TestPersonBuilder.NoTestPerson();
        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            JobAGTestContext context = await executor.CreateJobAGContext();
            try
            {
                // Step 1: Navigate to JobAG front page
                FrontPage frontPage = await context.GotoFrontPage();

                // Step 2: Accept cookies if popup appears
                await frontPage.AcceptCookies();

                // Step 3: Click "Log ind" to go to login, select nemlogin if present
                var (valgAfLogIndPage, nemLogIndPage) = await frontPage.ClickLogInd();
                
                // TODO : Different flows for different t-environments has to be fixed. For T12 there is an additional step in the login process.
                //await valgAfLogIndPage.LogIndMedNemLogin();

                // Step 4: Proceed to NemLog-in (clicks NemID button, loads page with tabs)
                await nemLogIndPage.OpenTestLogin();

                // Step 5: Enter credentials (now on the simulator form)
                var username = CrossDomainConfigurationExtensions.GetJobAGUsername();
                var password = CrossDomainConfigurationExtensions.GetJobAGPassword();
                TestUser user = new TestUser(username, password);
                await nemLogIndPage.UdfyldloginOplysninger(user);
                await nemLogIndPage.SubmitLogInd();

                // Step 6: Handle organization selection if present (after submit)
                await frontPage.HandleOrganizationSelectionIfPresent(JobAgUser.Company);
                await frontPage.WaitForLoggedInState();

                bool isLoggedIn = await frontPage.IsLoggedIn();
                Assert.That(isLoggedIn, Is.True, "Should be logged in as 'Log ud' button is present");

                // Step 7: Log out
                await frontPage.LogOut();
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
    [Test, Owner(Team.Virksomhed)]
    public async Task SearchCVs()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.Create();
        ITestPersonBuilder builder = TestPersonBuilder.NoTestPerson();
        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            JobAGTestContext context = await executor.CreateJobAGContext();
            try
            {
                // Step 1: Navigate to organisation page as company.
                FrontPage frontPage = await NavigateToOrganisationPage(context, JobAgUser.Company);

                // Step 2: Navigate to Search CV
                await frontPage.NavigateToCvSearch();

                // Step 3: Validate Search Results
                bool hasSearchResults = await frontPage.CanSearchCvs();
                Assert.That(hasSearchResults, Is.True, "Table in CV Search should be populated");

                // Step 4: Logout
                await frontPage.LogOut();
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }

    [Test, Owner(Team.Virksomhed)]
    public async Task CreateJobAd()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.Create();
        ITestPersonBuilder builder = TestPersonBuilder.NoTestPerson();
        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            JobAGTestContext context = await executor.CreateJobAGContext();
            try
            {
                // Step 1: Navigate to organisation page as company.
                FrontPage frontPage = await NavigateToOrganisationPage(context, JobAgUser.Company);

                // Step 2: Navigate to Create Job Ad
                await frontPage.NavigateToCreateJobAd();

                // Step 3: Validate Search Results
                bool createJobAd = await frontPage.CreateJobAdByForm();
                Assert.That(createJobAd, Is.True, "Reciept from created job ad should have been recieved");

                // Step 4: Logout
                await frontPage.LogOut();
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }

    [Test, Owner(Team.Virksomhed)]
    public async Task CreateJobOrder()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.Create();
        ITestPersonBuilder builder = TestPersonBuilder.NoTestPerson();
        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            JobAGTestContext context = await executor.CreateJobAGContext();
            try
            {
                // Step 1: Navigate to organisation page as company.
                FrontPage frontPage = await NavigateToOrganisationPage(context, JobAgUser.Company);

                // Step 2: Navigate to Create Job Ad
                await frontPage.NavigateToJobOrder();

                // Step 3: Validate Search Results
                bool createJobAd = await frontPage.CreateJobOrderByForm();
                Assert.That(createJobAd, Is.True, "Reciept from created job order should have been recieved");

                // Step 4: Logout
                await frontPage.LogOut();
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }

    private static async Task<FrontPage> NavigateToOrganisationPage(JobAGTestContext context, JobAgUser asUser)
    {
        // Step 1: Navigate to JobAG front page
        FrontPage frontPage = await context.GotoFrontPage();

        // Step 2: Accept cookies if popup appears
        await frontPage.AcceptCookies();

        // Step 3: Click "Log ind" to go to login, select nemlogin if present
        var (valgAfLogIndPage, nemLogIndPage) = await frontPage.ClickLogInd();

        // Step 4: Proceed to NemLog-in (clicks NemID button, loads page with tabs)
        await nemLogIndPage.OpenTestLogin();

        // Step 5: Enter credentials (now on the simulator form)
        var username = CrossDomainConfigurationExtensions.GetJobAGUsername();
        var password = CrossDomainConfigurationExtensions.GetJobAGPassword();
        TestUser user = new TestUser(username, password);
        await nemLogIndPage.UdfyldloginOplysninger(user);
        await nemLogIndPage.SubmitLogInd();

        // Step 6: Handle organization selection if present (after submit)
        await frontPage.HandleOrganizationSelectionIfPresent(asUser);
        await frontPage.WaitForLoggedInState();
        return frontPage;
    }


}