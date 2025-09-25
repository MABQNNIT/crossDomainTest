using Star.CrossDomainTest.Common;
using Star.CrossDomainTest.Common.Helpers.Container;
using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.CrossDomainTest.Infrastructure.Facades.Brugeradministration_ext.PageObjects;
using Star.Foundation.WebApiCore.TestSuite.Attributes;

namespace Star.CrossDomainTest.Tests.Brugeradministration;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
[Category("UiTest")]
public class BrugeradministrationTest : TestBase
{
    /// <summary>
    /// Verify that Brugeradministration page loads successfully and Test IDP login flow works
    /// </summary>
    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    [Category("Miljoesikring")]
    [TestCase(LoginType.CBA)]
    [TestCase(LoginType.LBA)]
    public async Task Perform_TestIDP_Login_Flow(LoginType loginType)
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            // Create Brugeradministration context using the new architecture
            var brugeradministrationContext = await executor.CreateBrugeradministrationContext();

            // Navigate to front page
            var frontPage = await brugeradministrationContext.GotoFrontPage();

            // Verify the page loaded successfully
            await frontPage.VerifyPageLoadedSuccessfully();

            // Get and verify the page title
            string pageTitle = await frontPage.GetPageTitle();
            Assert.That(string.IsNullOrEmpty(pageTitle), Is.False, "Page title should not be empty");

            // Click the "Log ind" link to start login flow
            var loginRedirectPage = await frontPage.ClickLogIndLink();

            // Click the "Test IDP" button
            var testIdpPage = await loginRedirectPage.ClickTestIdpButton();

            // Perform the complete test IDP login flow
            var dashboardPage = await testIdpPage.PerformTestIdpLogin(loginType);

            // Verify login was successful
            await dashboardPage.VerifyLoginSuccess();
        }
    }

    /// <summary>
    /// Test more granular login flow with custom selections
    /// </summary>
    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    [Category("Miljoesikring")]
    public async Task Perform_Custom_TestIDP_Login_Flow()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            // Create Brugeradministration context
            var brugeradministrationContext = await executor.CreateBrugeradministrationContext();

            // Navigate to front page and start login flow
            var frontPage = await brugeradministrationContext.GotoFrontPage();
            await frontPage.VerifyPageLoadedSuccessfully();
            
            var loginRedirectPage = await frontPage.ClickLogIndLink();
            var testIdpPage = await loginRedirectPage.ClickTestIdpButton();

            // Perform step-by-step login with custom selections
            await testIdpPage.SelectBusinessRole("5"); // LBA
            await testIdpPage.SelectAccessRole("STAR");
            await testIdpPage.SelectOrganization("10;5"); // JobAG
            await testIdpPage.SelectNemLoginLogonType("professional");
            
            var dashboardPage = await testIdpPage.CompleteLogin();

            // Verify login was successful
            await dashboardPage.VerifyLoginSuccess();
        }
    }

    /// <summary>
    /// Simple test to verify page loads without performing login
    /// </summary>
    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    [Category("Miljoesikring")]
    public async Task VerifyBrugeradministrationPageLoads()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            // Create Brugeradministration context
            var brugeradministrationContext = await executor.CreateBrugeradministrationContext();

            // Navigate to front page
            var frontPage = await brugeradministrationContext.GotoFrontPage();

            // Verify the page loaded successfully
            await frontPage.VerifyPageLoadedSuccessfully();

            // Get and verify the page title
            string pageTitle = await frontPage.GetPageTitle();
            Assert.That(string.IsNullOrEmpty(pageTitle), Is.False, "Page title should not be empty");
            
            Console.WriteLine($"Successfully loaded Brugeradministration with title: {pageTitle}");
        }
    }
}
