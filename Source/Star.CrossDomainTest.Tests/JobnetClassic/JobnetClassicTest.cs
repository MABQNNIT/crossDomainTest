using System.Threading;
using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.CrossDomainTest.Infrastructure.Facades.JobnetClassic_ext;
using Star.CrossDomainTest.Infrastructure.Facades.JobnetClassic_ext.PageObjects;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.WebApiCore.TestSuite.Attributes;
using Star.JobSearch.CodeLists;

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
        TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();
        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            try
            {
                // Create Jobnet Classic context using the new architecture
                var jobnetClassicContext = await executor.CreateJobnetClassicContext();
                
                // 1. Navigate to front page first
                var frontPage = await jobnetClassicContext.NavigateToFrontPage();
                
                // 2. Check available job positions (verifies Ankiro job status)
                await frontPage.VerifyAnkiroJobStatus();
                int availablePositions = await frontPage.GetAvailablePositionsCount();
                int newPositions = await frontPage.GetNewAvailablePositionsCount();
                Console.WriteLine($"Job statistics - Total available: {availablePositions}, New since yesterday: {newPositions}");
                
                // 3. Navigate to login page and login
                var loginPage = await frontPage.NavigateToUsernamePasswordLogin();
                var myPage = await loginPage.LoginWithCredentials();
                
                // 4. Navigate to MyPage and verify login
                await myPage.NavigateToMyPage();
                bool isLoggedIn = await myPage.IsLoggedIn();
                Assert.That(isLoggedIn, Is.True, "Failed to log in to Jobnet Classic");
                Console.WriteLine("Login successful - proceeding with unemployment registration");

                // 5. UNEMPLOYMENT REGISTRATION FLOW
                // Tilmeld borger fra Min Side - Navigate to Plans and Schedules
                var plansAndSchedulesPage = await myPage.NavigateToPlansAndSchedules();
                Console.WriteLine("Navigated to 'Planer og Aftaler'");

                // Navigate to Registration/Deregistration (Til- og afmelding)
                var registrationSelectionPage = await plansAndSchedulesPage.NavigateToRegistrationSelection();

                // MISSING STEP: Click "Meld dig ledig" 
                var registrationFlowPage = await registrationSelectionPage.NavigateToRegistration();

                // Then continue with benefit selection
                await registrationFlowPage.SelectBenefitTypeAndContinue(seekSocialSecurityBenefit: true);
                Console.WriteLine("Completed Step 1: Selected benefit type");
                
                // Step 2: Select full unemployment and continue
                await registrationFlowPage.SelectUnemploymentLevelAndContinue(fullyUnemployed: true);
                Console.WriteLine("Completed Step 2: Selected full unemployment");
                
                // Step 3: Save the registration
                var receiptPage = await registrationFlowPage.SaveRegistration();
                Console.WriteLine("Completed Step 3: Saved registration");
                
                // 6. Verify successful registration
                bool registrationSuccess = await receiptPage.IsRegistrationSuccessful();
                Assert.That(registrationSuccess, Is.True, "Failed to complete unemployment registration");
                
                string receiptDate = await receiptPage.GetReceiptDate();
                Console.WriteLine($"Registration successful! Receipt date: {receiptDate}");
                
                Console.WriteLine("Test completed successfully: Ankiro job verified, login successful, and unemployment registration completed");


                // DESELECT FLOW
                myPage = await receiptPage.ReturnToFrontPage();
                Console.WriteLine("Returned to front page - now proceeding with deregistration");

                plansAndSchedulesPage = await myPage.NavigateToPlansAndSchedules();
                Console.WriteLine("Navigated to 'Planer og Aftaler' for deregistration");

                registrationSelectionPage = await plansAndSchedulesPage.NavigateToRegistrationSelection();
                Console.WriteLine("Navigated to 'Til- og afmelding' selection page for deregistration");

                // Choose to DEREGISTER this time
                var deregistrationFlowPage = await registrationSelectionPage.NavigateToDeregistration();
                Console.WriteLine("Selected 'Afmeld dig som ledig' (Deregister from unemployment)");

                // Select reason: Got a full-time job, with today's date
                await deregistrationFlowPage.SelectDeregistrationReasonAndDate("job");
                Console.WriteLine("Selected deregistration reason: Got full-time job and set today's date");

                // Complete the deregistration
                var deregistrationReceiptPage = await deregistrationFlowPage.CompleteDeregistration();
                Console.WriteLine("Completed deregistration process");

                // 8. Verify successful deregistration
                bool deregistrationSuccess = await deregistrationReceiptPage.IsDeregistrationSuccessful();
                Assert.That(deregistrationSuccess, Is.True, "Failed to complete unemployment deregistration");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Test failed: {ex.Message}");
               Console.WriteLine(ex.StackTrace);
                throw;
            }
        }
    }
}