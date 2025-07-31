using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.Foundation.WebApiCore.TestSuite.Attributes;

namespace Star.CrossDomainTest.Tests.JobnetClassic;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
[Category("UiTest")]
public class JobnetClassicTest : TestBase
{
    /// <summary>
    /// TEK-4322
    /// Complete test flow: Ankiro job verification, login, and unemployment registration
    /// </summary>
    /// <returns></returns>
    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    [Category("Miljoesikring")]
    public async Task LoginToJobnetClassic_CompleteUnemploymentRegistration()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.Create();
        ITestPersonBuilder builder = TestPersonBuilder.NoTestPerson();
        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            try
            {
                // Create Jobnet Classic context using the new architecture
                var jobnetClassicContext = await executor.CreateJobnetClassicContext();

                // Navigate to front page first
                var frontPage = await jobnetClassicContext.NavigateToFrontPage();

                // Check available job positions (verifies Ankiro job status)
                await frontPage.VerifyAnkiroJobStatus();
                int availablePositions = await frontPage.GetAvailablePositionsCount();
                int newPositions = await frontPage.GetNewAvailablePositionsCount();

                // Navigate to login page and login
                var loginPage = await frontPage.NavigateToUsernamePasswordLogin();
                var myPage = await loginPage.LoginWithCredentials();

                // Navigate to MyPage and verify login
                await myPage.NavigateToMyPage();
                bool isLoggedIn = await myPage.IsLoggedIn();
                Assert.That(isLoggedIn, Is.True, "Failed to log in to Jobnet Classic");

                // UNEMPLOYMENT REGISTRATION FLOW
                // Tilmeld borger fra Min Side - Navigate to Plans and Schedules
                var plansAndSchedulesPage = await myPage.NavigateToPlansAndSchedules();

                // Navigate to Registration/Deregistration (Til- og afmelding)
                var registrationSelectionPage = await plansAndSchedulesPage.NavigateToRegistrationSelection();

                // Click "Meld dig ledig" 
                var registrationFlowPage = await registrationSelectionPage.NavigateToRegistration();

                // Then continue with benefit selection
                await registrationFlowPage.SelectBenefitTypeAndContinue(seekSocialSecurityBenefit: true);

                // Select full unemployment and continue
                await registrationFlowPage.SelectUnemploymentLevelAndContinue(fullyUnemployed: true);

                // Save the registration
                var receiptPage = await registrationFlowPage.SaveRegistration();

                // Verify successful registration
                bool registrationSuccess = await receiptPage.IsRegistrationSuccessful();
                Assert.That(registrationSuccess, Is.True, "Failed to complete unemployment registration");

                // DESELECT FLOW
                myPage = await receiptPage.ReturnToFrontPage();

                plansAndSchedulesPage = await myPage.NavigateToPlansAndSchedules();

                registrationSelectionPage = await plansAndSchedulesPage.NavigateToRegistrationSelection();

                // Choose to DEREGISTER this time
                var deregistrationFlowPage = await registrationSelectionPage.NavigateToDeregistration();

                // Select reason: Got a full-time job, with today's date
                await deregistrationFlowPage.SelectDeregistrationReasonAndDate("job");

                // Complete the deregistration
                var deregistrationReceiptPage = await deregistrationFlowPage.CompleteDeregistration();

                // Verify successful deregistration
                bool deregistrationSuccess = await deregistrationReceiptPage.IsDeregistrationSuccessful();
                Assert.That(deregistrationSuccess, Is.True, "Failed to complete unemployment deregistration");
            }
            catch (Exception ex)
            {
                throw new Exception($"Exception: {ex.Message}");
            }
        }
    }
}