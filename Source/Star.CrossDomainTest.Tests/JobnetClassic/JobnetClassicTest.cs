using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.Foundation.Framework.Configuration;
using Star.Foundation.WebApiCore.TestSuite.Attributes;
using System.Text.RegularExpressions;
using Star.CrossDomainTest.Common;
using Star.CrossDomainTest.Common.Helpers.Container;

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
    //[Category("Miljoesikring")]
    public async Task LoginToJobnetClassic_CompleteUnemploymentRegistration()
    {
        // Temporary fix to not run this test in 25-2 where we dynamically detect the environment from the JobnetClassic URL in config.
        var configuration = ConfigurationHelper.GetStarConfigurationRoot();
        string jobnetUrl = configuration["Network:jobnetclassic:ExternalUrl"] ?? throw new Exception("JobnetClassic URL not found in configuration");
        var uri = new Uri(jobnetUrl);
        var match = Regex.Match(uri.Host, @"t\d+");
        if (!match.Success)
        {
            Assert.Ignore("Cannot determine environment from JobnetClassic URL");
        }
        string env = match.Value.ToLowerInvariant();
        var allowedEnvs = new[] { "t3", "t4", "t9", "t11" };
        if (!allowedEnvs.Contains(env))
        {
            Assert.Ignore($"Test skipped on environment {env} (only runs on t3, t4, t9, t11)");
        }

        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();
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

                // Check if already registered (registration link not available); if so, deregister first
                if (!await registrationSelectionPage.IsRegistrationAvailable())
                {
                    var initialDeregistrationFlowPage = await registrationSelectionPage.NavigateToDeregistration();
                    await initialDeregistrationFlowPage.SelectDeregistrationReasonAndDate("job");
                    var initialDeregistrationReceiptPage = await initialDeregistrationFlowPage.CompleteDeregistration();
                    bool initialDeregistrationSuccess = await initialDeregistrationReceiptPage.IsDeregistrationSuccessful();
                    Assert.That(initialDeregistrationSuccess, Is.True, "Failed to complete initial unemployment deregistration");
                    myPage = await initialDeregistrationReceiptPage.ReturnToFrontPage();
                    // Navigate back to registration selection
                    plansAndSchedulesPage = await myPage.NavigateToPlansAndSchedules();
                    registrationSelectionPage = await plansAndSchedulesPage.NavigateToRegistrationSelection();
                    // Verify registration is now available after deregistration
                    Assert.That(await registrationSelectionPage.IsRegistrationAvailable(), Is.True, "Registration link not available after initial deregistration");
                }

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