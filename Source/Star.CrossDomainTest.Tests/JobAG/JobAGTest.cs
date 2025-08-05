using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.CrossDomainTest.Infrastructure.Facades.JobAG_ext;
using Star.CrossDomainTest.Infrastructure.Facades.JobAG_ext.PageObjects;
using Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.WebApiCore.TestSuite.Attributes;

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
    public async Task VerifyJobAGLoginWithNemLogIn()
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
                await frontPage.HandleOrganizationSelectionIfPresent();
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
}