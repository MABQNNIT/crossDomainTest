using Star.CrossDomainTest.Common;
using Star.CrossDomainTest.Common.Helpers.Container;
using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.CrossDomainTest.Infrastructure.Facades.Vitas_ext;
using Star.CrossDomainTest.Infrastructure.Facades.Vitas_ext.PageObjects;
using Star.Foundation.WebApiCore.TestSuite.Attributes;

namespace Star.CrossDomainTest.Tests.Vitas;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
[Category("UiTest")]
public class VitasTest : TestBase
{
    /// <summary>
    /// TEK-4326
    /// </summary>
    /// <returns></returns>
    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    public async Task TestVitasLoginAndCheckCounters()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();
        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            VitasTestContext context = await executor.CreateVitasContext();
            try
            {
                // Step 1: Navigate to VITAS login page
                LoginPage loginPage = await context.GotoLoginPage();

                // Step 2: Login with credentials
                FrontPage frontPage = await loginPage.LoginWithCredentials();

                // Step 3: Check that "Sendte Klager" returns a valid number (including 0)
                int sendteKlagerCount = await frontPage.GetSendteKlagerCount();
                Assert.That(sendteKlagerCount, Is.GreaterThanOrEqualTo(0), "Sendte Klager should return a valid number (0 or greater)");

                // Step 4: Check that "Tillægsbevillinger" returns a valid number (including 0)
                int tillaegsbevllingerCount = await frontPage.GetTillaegsbevllingerCount();
                Assert.That(tillaegsbevllingerCount, Is.GreaterThanOrEqualTo(0), "Tillægsbevillinger should return a valid number (0 or greater)");
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }

    /// <summary>
    /// Test successful login with Patrick.Swayze through municipality flow
    /// </summary>
    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    public async Task TestKorsbaekLoginSuccessWithPatrickSwayze()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();
        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            VitasTestContext context = await executor.CreateVitasContext();
            try
            {
                // Step 1: Navigate through municipality flow to Korsbæk login page
                KorsbaekLoginPage loginPage = await context.GotoKorsbaekLoginPage();

                // Step 2: Login with Patrick.Swayze credentials
                FrontPage frontPage = await loginPage.LoginWithCredentials("Patrick.Swayze", "Onboarding123");

                // Step 3: Verify that we're on the front page (successful login)
                await frontPage.AcceptCookies();
                bool isFrontPageVisible = await frontPage.IsFrontPageVisible();
                Assert.That(isFrontPageVisible, Is.True, "Should be on the front page after successful login");
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }

    /// <summary>
    /// Test successful login with Patrick.Swayze through municipality flow
    /// </summary>
    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    public async Task TestKorsbaekLoginSuccessNonAdministratorWitJohnWayne()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();
        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            VitasTestContext context = await executor.CreateVitasContext();
            try
            {
                // Step 1: Navigate through municipality flow to Korsbæk login page
                KorsbaekLoginPage loginPage = await context.GotoKorsbaekLoginPage();

                // Step 2: Login with Patrick.Swayze credentials
                FrontPage frontPage = await loginPage.LoginWithCredentials("John.Wayne", "Onboarding123");

                // Step 3: Verify that we're on the front page (successful login)
                await frontPage.AcceptCookies();
                bool isFrontPageVisible = await frontPage.IsFrontPageVisible();
                Assert.That(isFrontPageVisible, Is.True, "Should be on the front page after successful login");
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }

    /// <summary>
    /// Test rejected login with Antonio.banderas through municipality flow
    /// </summary>
    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    public async Task TestKorsbaekLoginRejectedWithAntonioBanderas()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();
        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            VitasTestContext context = await executor.CreateVitasContext();
            try
            {
                // Step 1: Navigate through municipality flow to Korsbæk login page
                KorsbaekLoginPage loginPage = await context.GotoKorsbaekLoginPage();

                // Step 2: Login with Antonio.banderas credentials (expecting denial)
                AccessDeniedPage accessDeniedPage = await loginPage.LoginWithCredentialsExpectingDenial("Antonio.banderas", "Onboarding123");

                // Step 3: Verify that we see the access denied message
                bool isAccessDeniedVisible = await accessDeniedPage.IsAccessDeniedMessageVisible();
                Assert.That(isAccessDeniedVisible, Is.True, "Access denied message should be visible");

                // Step 4: Verify the heading text
                string headingText = await accessDeniedPage.GetHeadingText();
                Assert.That(headingText, Is.EqualTo("Adgangsanmodning afvist"), "Heading should match expected denial message");

                // Step 5: Verify the message text contains the expected content
                string messageText = await accessDeniedPage.GetMessageText();
                Assert.That(messageText, Does.Contain("Din adgangsanmodning er afvist"), "Message should contain denial text");
                Assert.That(messageText, Does.Contain("Du skal kontakte din FKA administrator"), "Message should contain FKA administrator reference");
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }

    /// <summary>
    /// Test Virksomhed login flow via MitID test login
    /// Step 1: Navigate through flow and attempt login
    /// </summary>
    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    public async Task TestVirksomhedLoginViaMitId()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();
        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            VitasTestContext context = await executor.CreateVitasContext();
            try
            {
                // Step 1: Navigate through Virksomhed flow to MitID test login page
                MitIdTestLoginPage loginPage = await context.GotoVirksomhedLoginPage();

                // Step 2: Login with test credentials (Tecla772 / Test1234)
                FrontPage frontPage = await loginPage.LoginWithCredentials("Tecla772", "Test1234");

                // Step 3: Verify that we're on the front page (successful login)
                await frontPage.AcceptCookies();
                bool isFrontPageVisible = await frontPage.IsFrontPageVisible();
                Assert.That(isFrontPageVisible, Is.True, "Should be on the front page after successful login");
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}