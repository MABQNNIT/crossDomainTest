using Star.CrossDomainTest.Common;
using Star.CrossDomainTest.Common.Helpers;
using Star.CrossDomainTest.Common.Helpers.Container;
using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.CrossDomainTest.Infrastructure.Facades.JobAG_ext;
using Star.CrossDomainTest.Infrastructure.Facades.JobAG_ext.Helpers;
using Star.CrossDomainTest.Infrastructure.Facades.JobAG_ext.PageObjects;
using Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;
using Star.Foundation.WebApiCore.TestSuite.Attributes;

namespace Star.CrossDomainTest.Tests.JobAG;

public static class JobAGTestConfig
{
    public static string GetJobAGUsername()
    {
        return "Marley16779" ?? throw new ApplicationException("JobAG:Username not found in configuration");
    }

    public static string GetJobAGPassword()
    {
        return "StarTester1234!" ?? throw new ApplicationException("JobAG:Username not found in configuration"); ;
    }
}

[Parallelizable(ParallelScope.Self)]
[TestFixture]
[Category("UiTest")]
public class JobAGTest : TestBase
{
    [Test, Owner(Team.Virksomhed)]
    [JiraIssue("VIRK-14559")]
    [Category("Miljoesikring")]
    public async Task SearchCVs()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();
        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            JobAGTestContext context = await executor.CreateJobAGContext();

            // Step 1: Navigate to organisation page as company.
            FrontPage frontPage = await NavigateToOrganisationPage(context, JobAgUser.Company);

            // Step 2: Navigate to Search CV
            SearchCvsPage searchCvsPage = await frontPage.NavigateToCvSearch();

            // Step 3: Validate Search Results
            bool hasSearchResults = await searchCvsPage.CanSearchCvs();
            Assert.That(hasSearchResults, Is.True, "Table in CV Search should be populated with rows");

            // Step 4: Logout
            await searchCvsPage.LogOut();
        }
    }

    [Test, Owner(Team.Virksomhed)]
    [JiraIssue("VIRK-14559")]
    [Ignore("Test is not ready yet")]
    public async Task CreateJobAd()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();
        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            JobAGTestContext context = await executor.CreateJobAGContext();

            // Step 1: Navigate to organisation page as company.
            FrontPage frontPage = await NavigateToOrganisationPage(context, JobAgUser.Company);

            // Step 2: Navigate to Create Job Ad
            CreateJobAdPage createJobAdPage = await frontPage.NavigateToCreateJobAd();

            // Step 3: Validate Search Results
            bool createJobAd = await createJobAdPage.CreateJobAdByForm();
            Assert.That(createJobAd, Is.True, "Reciept from created job ad should have been recieved");

            // Step 4: Logout
            await createJobAdPage.LogOut();
        }
    }

    [Test, Owner(Team.Virksomhed)]
    [JiraIssue("VIRK-14559")]
    [Ignore("Test is not ready yet")]
    public async Task CreateJobOrder()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();
        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            JobAGTestContext context = await executor.CreateJobAGContext();

            // Step 1: Navigate to organisation page as company.
            FrontPage frontPage = await NavigateToOrganisationPage(context, JobAgUser.Company);

            // Step 2: Navigate to Create Job Ad
            CreateJobOrderPage createJobOrderPage = await frontPage.NavigateToJobOrder();

            // Step 3: Validate Search Results
            bool createJobAd = await createJobOrderPage.CreateJobOrderByForm();
            Assert.That(createJobAd, Is.True, "Reciept from created job order should have been recieved");

            // Step 4: Logout
            await createJobOrderPage.LogOut();

        }
    }

    private static async Task<FrontPage> NavigateToOrganisationPage(JobAGTestContext context, JobAgUser asUser)
    {
        // Step 1: Navigate to JobAG front page
        FrontPage frontPage = await context.GotoFrontPage();

        // Step 2: Accept cookies if popup appears
        await frontPage.AcceptCookies();

        // Step 3: Click "Log ind" to go to login, select nemlogin if present
        var nemLogIndPage = await frontPage.ClickLogInd();

        // Step 4: Proceed to NemLog-in (clicks NemID button, loads page with tabs)
        await nemLogIndPage.OpenTestLogin();

        // Step 5: Enter credentials (now on the simulator form)
        var username = JobAGTestConfig.GetJobAGUsername();
        var password = JobAGTestConfig.GetJobAGPassword();
        TestUser user = new TestUser(username, password);
        await nemLogIndPage.UdfyldloginOplysninger(user);
        await nemLogIndPage.SubmitLogInd();

        // Step 6: Handle organization selection if present (after submit)
        await frontPage.HandleOrganizationSelectionIfPresent(asUser);
        await frontPage.WaitForLoggedInState();

        // Step 7: Assert we are logged in
        bool isLoggedIn = await frontPage.IsLoggedIn();
        Assert.That(isLoggedIn, Is.True, "Should be logged in as 'Log ud' button is not present");

        await Task.Delay(2000); // Small delay to load DOM

        // Step 8: Handle contact person creation, if MitId user is not assigned.
        if (frontPage.shouldCreateContactPerson())
        {
            var createContactPersonPage = await frontPage.CreateContactPerson();
            await createContactPersonPage.Goto();
            bool canCreateContactPerson = await createContactPersonPage.CreateContactPerson();
            
            Assert.That(canCreateContactPerson, Is.True, "Creating MitId user as a contact person was not possible");

            await frontPage.Goto();
        }

        // Step 9: We have now properly landed on the front page and are ready to run tests.
        return frontPage;
    }
}