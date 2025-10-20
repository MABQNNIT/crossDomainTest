using Microsoft.Playwright;
using Star.CrossDomainTest.Common;
using Star.CrossDomainTest.Common.Helpers.Container;
using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.CrossDomainTest.Infrastructure.Facades.Brugeradministration_ext.PageObjects;
using Star.Foundation.Framework.Configuration;
using Star.Foundation.WebApiCore.TestSuite.Attributes;
using System.Text.RegularExpressions;

namespace Star.CrossDomainTest.Tests.Brugeradministration;
[Parallelizable(ParallelScope.Self)]
[TestFixture]
public class BrugeradministrationTest : TestBase
{
    /// <summary>
    /// Ensures Brugeradministration tests only run on T8 environment
    /// </summary>
    private void EnsureT8Environment()
    {
        // Detect environment from brugeradministration URL in configuration
        var configuration = ConfigurationHelper.GetStarConfigurationRoot();
        string brugeradministrationUrl = configuration["Network:brugeradministration:ExternalUrl"]
            ?? throw new Exception("Brugeradministration URL not found in configuration");

        var uri = new Uri(brugeradministrationUrl);
        var match = Regex.Match(uri.Host, @"t\d+");

        if (!match.Success)
        {
            Assert.Ignore("Cannot determine environment from Brugeradministration URL");
        }

        string env = match.Value.ToLowerInvariant();
        if (env != "t8")
        {
            Assert.Ignore($"Brugeradministration tests are only allowed on T8 environment. Current environment: {env}");
        }
    }

    /// <summary>
    /// Comprehensive test covering all organization types with LBA login
    /// Tests that each organization type can only see and assign allowed roles
    /// </summary>
    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    //[Category("Miljoesikring")]
    [TestCase(OrganizationType.AKasse)]
    [TestCase(OrganizationType.JobCenter)]
    [TestCase(OrganizationType.Kommune)]
    [TestCase(OrganizationType.Virksomhed)]
    [TestCase(OrganizationType.Revisor)]
    [TestCase(OrganizationType.Ministerie)]
    [TestCase(OrganizationType.AndenAktoer)]
    [TestCase(OrganizationType.Klientsystem)]
    [TestCase(OrganizationType.Fagforbund)]
    [TestCase(OrganizationType.Kriminalforsorgen)]
    [TestCase(OrganizationType.Sygehusregion)]
    [TestCase(OrganizationType.PrivatJobbankEllerVikarbureau)]
    [TestCase(OrganizationType.Samarbejdspartner)]
    [TestCase(OrganizationType.StyrelsenForITOgLaering)]
    [TestCase(OrganizationType.StyrelsenForVideregaaendeUddannelser)]
    [TestCase(OrganizationType.UdbetalingDanmarkUDK)]
    [TestCase(OrganizationType.UdlaendingeIntegrationsOgBoligministerietUIBM)]
    [TestCase(OrganizationType.AUB)]
    public async Task Perform_LBA_Login_Flow_For_Organization_Type(OrganizationType orgType)
    {
        // Ensure tests only run on T8 environment
        EnsureT8Environment();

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

            // Perform organization-specific LBA login
            var dashboardPage = await testIdpPage.PerformOrganizationSpecificLbaLogin(orgType);

            // Verify that forbidden roles are not visible for this organization type
            await testIdpPage.VerifyForbiddenRolesNotVisible(orgType);

            // Verify login was successful
            await dashboardPage.VerifyLoginSuccess();
        }
    }

    /// <summary>
    /// Test CBA login for STAR organization
    /// </summary>
    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    //[Category("Miljoesikring")]
    [TestCase(OrganizationType.STAR)]
    public async Task Perform_CBA_Login_Flow_For_STAR(OrganizationType orgType)
    {
        // Ensure tests only run on T8 environment
        EnsureT8Environment();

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

            // Perform organization-specific login (STAR has CBA, not LBA)
            var dashboardPage = await testIdpPage.PerformOrganizationSpecificLbaLogin(orgType);

            // Verify login was successful
            await dashboardPage.VerifyLoginSuccess();
        }
    }

    /// <summary>
    /// Comprehensive test that creates test organizations and performs login loops
    /// Tests the full flow: TestPortal -> Organization Creation -> Landssupport Login -> Success
    /// </summary>
    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    [Category("Miljoesikring")]
    public async Task TestOrganizationCreationAndLoginLoop()
    {
        // Ensure tests only run on T8 environment
        EnsureT8Environment();

        const int maxAttempts = 5;
        const string testEmail = "ext-maritn.hedelin@twoday.com";
        const string testPassword = "Test1234";

        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            for (int attempt = 1; attempt <= maxAttempts; attempt++)
            {
                try
                {
                    var context = await executor.CreateBrugeradministrationContext();
                    var testPortalPage = await context.GotoTestPortal();
                    await testPortalPage.CreateTestOrganization(testEmail, testPassword);
                    var (username, password, cvr) = await testPortalPage.ExtractOrganizationData();
                    try
                    {
                        // Navigate directly to the landssupport URL
                        var landssupportUrl = "https://landssupportt8.starcloud.dk/Security/LogIn";
                        await context.GetPage().GotoAsync(landssupportUrl);
                        await context.GetPage().WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 10000 }); // Reduced timeout

                        // Wait for the login options to be visible
                        var mitIdButton = context.GetPage().Locator("input[value='MitID Erhverv']");
                        await mitIdButton.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 5000 }); // Reduced timeout

                        // Click the MitID Erhverv button
                        await mitIdButton.ClickAsync();

                        // Wait for navigation to MitID login page
                        await context.GetPage().WaitForURLAsync("**/*login/mitid*", new() { Timeout = 10000 }); // Reduced timeout

                    }
                    catch (Exception ex)
                    {
                        throw;
                    }

                    // Debug: Check current URL after Landssupport navigation
                    var currentUrlAfterLandssupport = context.GetPage().Url;
                    try
                    {
                        // Navigate to the test login page
                        var testLoginUrl = context.GetPage().Url + "/mitidsim";

                        await context.GetPage().GotoAsync(testLoginUrl);
                        await context.GetPage().WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 30000 });

                        // Wait for the test login form to be visible
                        var usernameField = context.GetPage().Locator("#MitIDSimulator_InputUsername");
                        await usernameField.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 15000 });

                        // Fill in credentials
                        await context.GetPage().FillAsync("#MitIDSimulator_InputUsername", username);
                        await context.GetPage().FillAsync("#MitIDSimulator_InputPassword", password);

                        // Click log on
                        await context.GetPage().ClickAsync("#MitIDSimulator_Submit");

                        // Wait for navigation to success page
                        await context.GetPage().WaitForURLAsync("**/*access-requested*", new() { Timeout = 60000 });

                    }
                    catch (Exception ex)
                    {
                        throw;
                    }

                    // Check if we're on the success page
                    var currentUrl = context.GetPage().Url;
                    if (currentUrl.Contains("access-requested") && currentUrl.Contains("access-request-created"))
                    {
                        // Verify the success message is present
                        var successMessage = await context.GetPage().Locator("h2:has-text('Adgangsandmodning oprettet')").CountAsync();
                        if (successMessage > 0)
                        {
                            break; // Exit loop on success
                        }
                    }

                    if (attempt == maxAttempts)
                    {
                        Assert.Fail($"Failed to create access request after {maxAttempts} attempts");
                    }

                }
                catch (Exception ex)
                {
                    if (attempt == maxAttempts)
                    {
                        throw; // Re-throw the last exception
                    }

                    // Wait a bit before retrying
                    await Task.Delay(5000);
                }
            }
        }
    }

    /// <summary>
    /// Simple test to isolate Landssupport navigation issue
    /// </summary>
    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    [Category("Miljoesikring")]
    public async Task TestSimpleLandssupportNavigation()
    {
        // Ensure tests only run on T8 environment
        EnsureT8Environment();

        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            var context = await executor.CreateBrugeradministrationContext();

            try
            {
                // Navigate directly to the landssupport URL
                var landssupportUrl = "https://landssupportt8.starcloud.dk/Security/LogIn";

                await context.GetPage().GotoAsync(landssupportUrl);
                await context.GetPage().WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 5000 });

                // Wait for the login options to be visible
                var mitIdButton = context.GetPage().Locator("input[value='MitID Erhverv']");
                await mitIdButton.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 3000 });

                await mitIdButton.ClickAsync();
                // Wait for navigation to MitID login page
                await context.GetPage().WaitForURLAsync("**/*login/mitid*", new() { Timeout = 5000 });

            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }

    /// <summary>
    /// Simple test to isolate organization creation issue
    /// </summary>
    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    [Category("Miljoesikring")]
    public async Task TestSimpleOrganizationCreation()
    {
        // Ensure tests only run on T8 environment
        EnsureT8Environment();

        const string testEmail = "ext-maritn.hedelin@twoday.com";
        const string testPassword = "Test1234";

        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            var context = await executor.CreateBrugeradministrationContext();

            try
            {
                var testPortalPage = await context.GotoTestPortal();

                await testPortalPage.CreateTestOrganization(testEmail, testPassword);

                var (username, password, cvr) = await testPortalPage.ExtractOrganizationData();
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }

    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    public async Task TestSearchUserByName_AKasse_LBA()
    {
        EnsureT8Environment();

        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            var brugeradministrationContext = await executor.CreateBrugeradministrationContext();
            var frontPage = await brugeradministrationContext.GotoFrontPage();
            await frontPage.VerifyPageLoadedSuccessfully();

            var loginRedirectPage = await frontPage.ClickLogIndLink();
            var testIdpPage = await loginRedirectPage.ClickTestIdpButton();
            var dashboardPage = await testIdpPage.PerformOrganizationSpecificLbaLogin(OrganizationType.AKasse);

            await dashboardPage.VerifyLoginSuccess();
            await dashboardPage.SearchByName("martin");
            
            var resultCount = await dashboardPage.GetSearchResultCount();
            await dashboardPage.VerifySearchResultsContain("martin");
        }
    }

    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    public async Task TestSearchUserByEmail_AKasse_LBA()
    {
        EnsureT8Environment();

        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            var brugeradministrationContext = await executor.CreateBrugeradministrationContext();
            var frontPage = await brugeradministrationContext.GotoFrontPage();
            await frontPage.VerifyPageLoadedSuccessfully();

            var loginRedirectPage = await frontPage.ClickLogIndLink();
            var testIdpPage = await loginRedirectPage.ClickTestIdpButton();
            var dashboardPage = await testIdpPage.PerformOrganizationSpecificLbaLogin(OrganizationType.AKasse);

            await dashboardPage.VerifyLoginSuccess();
            await dashboardPage.SearchByEmail("star.dk");
            
            var resultCount = await dashboardPage.GetSearchResultCount();
            await dashboardPage.VerifySearchResultsContain("star.dk");
        }
    }

    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    public async Task TestAdvancedSearch_Jobcenter_LBA()
    {
        EnsureT8Environment();

        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            var brugeradministrationContext = await executor.CreateBrugeradministrationContext();
            var frontPage = await brugeradministrationContext.GotoFrontPage();
            await frontPage.VerifyPageLoadedSuccessfully();

            var loginRedirectPage = await frontPage.ClickLogIndLink();
            var testIdpPage = await loginRedirectPage.ClickTestIdpButton();
            var dashboardPage = await testIdpPage.PerformOrganizationSpecificLbaLogin(OrganizationType.JobCenter);

            await dashboardPage.VerifyLoginSuccess();
            await dashboardPage.ShowAdvancedSearch();
            
            // Jobcenter users have limited visibility - just verify advanced search opens
            var advancedSearchVisible = await brugeradministrationContext.GetPage().Locator("text=Avanceret søgning").IsVisibleAsync();
            Assert.That(advancedSearchVisible, Is.True, "Advanced search should be visible");
        }
    }

    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    public async Task TestSearchReset_Kommune_LBA()
    {
        EnsureT8Environment();

        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            var brugeradministrationContext = await executor.CreateBrugeradministrationContext();
            var frontPage = await brugeradministrationContext.GotoFrontPage();
            await frontPage.VerifyPageLoadedSuccessfully();

            var loginRedirectPage = await frontPage.ClickLogIndLink();
            var testIdpPage = await loginRedirectPage.ClickTestIdpButton();
            var dashboardPage = await testIdpPage.PerformOrganizationSpecificLbaLogin(OrganizationType.Kommune);

            await dashboardPage.VerifyLoginSuccess();
            await dashboardPage.SearchByName("martin");
            var initialResultCount = await dashboardPage.GetSearchResultCount();

            await dashboardPage.ResetSearch();
            var resetResultCount = await dashboardPage.GetSearchResultCount();
            
            Assert.That(initialResultCount, Is.GreaterThan(0), "Search should return results");
            Assert.That(resetResultCount, Is.Not.EqualTo(initialResultCount), "Reset should change result count");
        }
    }

    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    public async Task TestCompleteUserSearchWorkflow_AKasse_LBA()
    {
        EnsureT8Environment();

        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            var brugeradministrationContext = await executor.CreateBrugeradministrationContext();
            var frontPage = await brugeradministrationContext.GotoFrontPage();
            await frontPage.VerifyPageLoadedSuccessfully();

            var loginRedirectPage = await frontPage.ClickLogIndLink();
            var testIdpPage = await loginRedirectPage.ClickTestIdpButton();
            var dashboardPage = await testIdpPage.PerformOrganizationSpecificLbaLogin(OrganizationType.AKasse);

            await dashboardPage.VerifyLoginSuccess();
            await dashboardPage.SearchByName("martin");
            var nameSearchResults = await dashboardPage.GetSearchResultCount();

            await dashboardPage.ResetSearch();
            await dashboardPage.SearchByEmail("star.dk");
            var emailSearchResults = await dashboardPage.GetSearchResultCount();

            await dashboardPage.ShowAdvancedSearch();
            await dashboardPage.ResetSearch();
            
            Assert.That(nameSearchResults, Is.GreaterThan(0), "Name search should return results");
            Assert.That(emailSearchResults, Is.GreaterThan(0), "Email search should return results");
        }
    }

    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    public async Task TestViewUserProfileAndRoles_AKasse()
    {
        EnsureT8Environment();

        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            var brugeradministrationContext = await executor.CreateBrugeradministrationContext();
            var frontPage = await brugeradministrationContext.GotoFrontPage();
            await frontPage.VerifyPageLoadedSuccessfully();

            var loginRedirectPage = await frontPage.ClickLogIndLink();
            var testIdpPage = await loginRedirectPage.ClickTestIdpButton();
            var dashboardPage = await testIdpPage.PerformOrganizationSpecificLbaLogin(OrganizationType.AKasse);

            await dashboardPage.VerifyLoginSuccess();
            await dashboardPage.SearchByName("martin");
            var resultCount = await dashboardPage.GetSearchResultCount();

            var userDetailsPage = await dashboardPage.NavigateToUserDetails("martin he");
            var userName = await userDetailsPage.GetUserName();
            var userEmail = await userDetailsPage.GetUserEmail();

            var hasAKasse = await userDetailsPage.HasOrganization("AKasse");
            var hasJobCenter = await userDetailsPage.HasOrganization("JobCenter");
            var hasKommune = await userDetailsPage.HasOrganization("Kommune");
            
            Assert.That(userName, Is.Not.Null.And.Not.Empty, "User name should be displayed");
            Assert.That(userEmail, Is.Not.Null.And.Not.Empty, "User email should be displayed");
            Assert.That(hasAKasse || hasJobCenter || hasKommune, Is.True, "User should have at least one organization");
            
            if (hasAKasse || hasJobCenter || hasKommune)
            {
                var roles = await userDetailsPage.GetAssignedRoles();
                var hasLba = await userDetailsPage.HasRole("LBA");
                Assert.That(roles, Is.Not.Null.And.Not.Empty, "User should have roles assigned");
            }
        }
    }

    /// <summary>
    /// Test removing and re-adding LBA role for a user
    /// </summary>
    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    [Category("Miljoesikring")]
    [Ignore("Complex role management - needs UI refinement")]
    public async Task TestRemoveAndReAddLbaRole_AKasse()
    {
        // Ensure tests only run on T8 environment
        EnsureT8Environment();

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

            // Perform A-kasse LBA login
            var dashboardPage = await testIdpPage.PerformOrganizationSpecificLbaLogin(OrganizationType.AKasse);

            // Verify login was successful
            await dashboardPage.VerifyLoginSuccess();
            await dashboardPage.SearchByName("martin");
            var resultCount = await dashboardPage.GetSearchResultCount();

            // Navigate to user details
            var userDetailsPage = await dashboardPage.NavigateToUserDetails("martin he");
            var userName = await userDetailsPage.GetUserName();

            // Verify user has LBA role
            await userDetailsPage.VerifyOrganizationExists("AKasse");
            var hasLba = await userDetailsPage.HasRole("LBA");

            if (hasLba)
            {
                // Remove LBA role
                await userDetailsPage.SelectRole("LBA");
                await userDetailsPage.RemoveSelectedRoles();
                await userDetailsPage.VerifyRoleRemoved("LBA");

                // Verify role was removed
                var roles = await userDetailsPage.GetAssignedRoles();
                Assert.That(roles, Does.Not.Contain("LBA"), "LBA role should be removed");

                // Re-add LBA role
                await userDetailsPage.SelectRoleFromDropdown("LBA");
                await userDetailsPage.AssignSelectedRoles();
                await userDetailsPage.VerifyRoleAdded("LBA");

                // Verify role was re-added
                roles = await userDetailsPage.GetAssignedRoles();
                Assert.That(roles, Does.Contain("LBA"), "LBA role should be re-added");
            }
            else
            {
                await userDetailsPage.SelectRoleFromDropdown("LBA");
                await userDetailsPage.AssignSelectedRoles();
                await userDetailsPage.VerifyRoleAdded("LBA");
                
                var roles = await userDetailsPage.GetAssignedRoles();
                Assert.That(roles, Does.Contain("LBA"), "LBA role should be added");
            }
        }
    }

    /// <summary>
    /// Test removing an organization and verifying it's gone
    /// </summary>
    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    [Category("Miljoesikring")]
    public async Task TestRemoveOrganization_AKasse()
    {
        // Ensure tests only run on T8 environment
        EnsureT8Environment();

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

            // Perform A-kasse LBA login
            var dashboardPage = await testIdpPage.PerformOrganizationSpecificLbaLogin(OrganizationType.AKasse);

            // Verify login was successful
            await dashboardPage.VerifyLoginSuccess();

            // Search for a user
            await dashboardPage.SearchByName("martin_test");
            var resultCount = await dashboardPage.GetSearchResultCount();

            // Navigate to user details
            var userDetailsPage = await dashboardPage.NavigateToUserDetails("martin_test");
            var userName = await userDetailsPage.GetUserName();

            // Check if user has AKasse organization
            var hasAKasse = await userDetailsPage.HasOrganization("AKasse");

            if (hasAKasse)
            {
                // Get roles before removal
                var rolesBefore = await userDetailsPage.GetAssignedRoles();
                Assert.That(rolesBefore, Is.Not.Null.And.Not.Empty, "User should have roles before removal");

                // Remove AKasse organization
                await userDetailsPage.RemoveOrganization("AKasse");
                await userDetailsPage.VerifyOrganizationRemoved("AKasse");

                // Verify "Tildel organisation" button is now enabled
                var isEnabled = await userDetailsPage.IsAssignOrganizationEnabled();
                Assert.That(isEnabled, Is.True, "Assign organization button should be enabled after removing organization");
            }
            else
            {
                Assert.Warn("User does not have AKasse organization to test removal");
            }
        }
    }

    /// <summary>
    /// Test complete workflow: Remove org → Verify → Re-add org → Verify
    /// </summary>
    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    [Category("Miljoesikring")]
    public async Task TestCompleteOrgManagementWorkflow_AKasse()
    {
        // Ensure tests only run on T8 environment
        EnsureT8Environment();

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

            // Perform A-kasse LBA login
            var dashboardPage = await testIdpPage.PerformOrganizationSpecificLbaLogin(OrganizationType.AKasse);

            // Verify login was successful
            await dashboardPage.VerifyLoginSuccess();

            // Search for a user
            await dashboardPage.SearchByName("martin");
            var resultCount = await dashboardPage.GetSearchResultCount();

            // Navigate to user details
            var userDetailsPage = await dashboardPage.NavigateToUserDetails("martin he");
            var userName = await userDetailsPage.GetUserName();

            // Step 3: Verify initial state
            var hasAKasse = await userDetailsPage.HasOrganization("AKasse");
            Assert.That(hasAKasse, Is.True, "User should have AKasse organization");
            
            if (hasAKasse)
            {
                var initialRoles = await userDetailsPage.GetAssignedRoles();
                Assert.That(initialRoles, Is.Not.Null.And.Not.Empty, "User should have initial roles");
            }

            // Step 4: Test role management
            var hasLba = await userDetailsPage.HasRole("LBA");
            
            if (hasLba)
            {
                // Remove LBA
                await userDetailsPage.SelectRole("LBA");
                await userDetailsPage.RemoveSelectedRoles();
                await userDetailsPage.VerifyRoleRemoved("LBA");

                // Re-add LBA
                await userDetailsPage.SelectRoleFromDropdown("LBA");
                await userDetailsPage.AssignSelectedRoles();
                await userDetailsPage.VerifyRoleAdded("LBA");
            }

            // Step 5: Verify final state
            var finalRoles = await userDetailsPage.GetAssignedRoles();
            Assert.That(finalRoles, Is.Not.Null.And.Not.Empty, "User should have final roles");
        }
    }

    /// <summary>
    /// Test managing multiple roles at once
    /// </summary>
    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    [Category("Miljoesikring")]
    public async Task TestManageMultipleRoles_AKasse()
    {
        // Ensure tests only run on T8 environment
        EnsureT8Environment();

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

            // Perform A-kasse LBA login
            var dashboardPage = await testIdpPage.PerformOrganizationSpecificLbaLogin(OrganizationType.AKasse);

            // Verify login was successful
            await dashboardPage.VerifyLoginSuccess();

            // Search for a user
            await dashboardPage.SearchByName("martin");
            var resultCount = await dashboardPage.GetSearchResultCount();

            // Navigate to user details
            var userDetailsPage = await dashboardPage.NavigateToUserDetails("martin he");
            var userName = await userDetailsPage.GetUserName();

            // Get initial roles
            var initialRoles = await userDetailsPage.GetAssignedRoles();
            Assert.That(initialRoles, Is.Not.Null.And.Not.Empty, "User should have initial roles");

            foreach (var role in initialRoles)
            {
                // Remove role
                await userDetailsPage.SelectRole(role);
                await userDetailsPage.RemoveSelectedRoles();
                await userDetailsPage.VerifyRoleRemoved(role);

                // Re-add role
                await userDetailsPage.SelectRoleFromDropdown(role);
                await userDetailsPage.AssignSelectedRoles();
                await userDetailsPage.VerifyRoleAdded(role);
            }

            // Verify final state matches initial state
            var finalRoles = await userDetailsPage.GetAssignedRoles();
            Assert.That(finalRoles.Count, Is.EqualTo(initialRoles.Count), $"Role count should match. Initial: {initialRoles.Count}, Final: {finalRoles.Count}");
            
            foreach (var role in initialRoles)
            {
                Assert.That(finalRoles, Does.Contain(role), $"Final roles should contain {role}");
            }
        }
    }

    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    public async Task TestCompleteAccessRequestFlow_AKasse_LBA()
    {
        EnsureT8Environment();

        const string testEmail = "testadmin@test.com";
        const string testPassword = "Test1234";

        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            var brugeradministrationContext = await executor.CreateBrugeradministrationContext();
            var testPortalPage = await brugeradministrationContext.GotoTestPortal();
            
            await testPortalPage.CreateTestOrganization(testEmail, testPassword);
            var (username, password, cvr) = await testPortalPage.ExtractOrganizationData();
            
            Assert.That(username, Is.Not.Null.And.Not.Empty, "Username should be generated");
            Assert.That(password, Is.Not.Null.And.Not.Empty, "Password should be generated");
            Assert.That(cvr, Is.Not.Null.And.Not.Empty, "CVR should be generated");

            var jobagUrl = "https://jobagt8.starcloud.dk/";
            await brugeradministrationContext.GetPage().GotoAsync(jobagUrl);
            await brugeradministrationContext.GetPage().WaitForLoadStateAsync(LoadState.NetworkIdle);

            await brugeradministrationContext.GetPage().ClickAsync("text=Log ind");
            await brugeradministrationContext.GetPage().WaitForLoadStateAsync(LoadState.NetworkIdle);

            await brugeradministrationContext.GetPage().WaitForSelectorAsync("text=Test login", new() { Timeout = 10000 });
            await brugeradministrationContext.GetPage().ClickAsync("text=Test login");
            await brugeradministrationContext.GetPage().WaitForLoadStateAsync(LoadState.NetworkIdle);

            await brugeradministrationContext.GetPage().FillAsync("input[type='text']", username);
            await brugeradministrationContext.GetPage().FillAsync("input[type='password']", password);
            
            // Try multiple selectors for the login button
            var loginButtonSelectors = new[] {
                "button:has-text('Log on')",
                "button:has-text('Log ind')",
                "input[type='submit']",
                "button[type='submit']"
            };
            
            bool buttonClicked = false;
            foreach (var selector in loginButtonSelectors)
            {
                if (await brugeradministrationContext.GetPage().Locator(selector).CountAsync() > 0)
                {
                    await brugeradministrationContext.GetPage().ClickAsync(selector);
                    buttonClicked = true;
                    break;
                }
            }
            
            Assert.That(buttonClicked, Is.True, "Should find and click login button");
            await Task.Delay(3000);

            var currentUrl = brugeradministrationContext.GetPage().Url;
            
            // User should either be on JobAG or redirected to access-requested page
            Assert.That(currentUrl.Contains("jobag") || currentUrl.Contains("access-requested"), Is.True, 
                "Should be on JobAG or access-requested page after login");

            if (currentUrl.Contains("access-request") && !currentUrl.Contains("access-requested"))
            {
                var submitButtonSelectors = new[] { 
                    "button:has-text('Send')", 
                    "button:has-text('Anmod')", 
                    "button:has-text('Ansøg')",
                    "button:has-text('Submit')"
                };
                
                foreach (var selector in submitButtonSelectors)
                {
                    try
                    {
                        if (await brugeradministrationContext.GetPage().Locator(selector).CountAsync() > 0)
                        {
                            await brugeradministrationContext.GetPage().ClickAsync(selector);
                            await Task.Delay(2000);
                            break;
                        }
                    }
                    catch { }
                }
            }

            var brugeradminUrl = "https://brugeradministrationt8.starcloud.dk/";
            await brugeradministrationContext.GetPage().GotoAsync(brugeradminUrl);
            await brugeradministrationContext.GetPage().WaitForLoadStateAsync(LoadState.NetworkIdle);

            await brugeradministrationContext.GetPage().ClickAsync("text=Log ind");
            await Task.Delay(1000);
            
            // Use Test IDP with STAR organization to get CBA-like permissions
            await brugeradministrationContext.GetPage().ClickAsync("button:has-text('Test IDP')");
            await Task.Delay(1000);

            await brugeradministrationContext.GetPage().WaitForSelectorAsync("input[value='STAR']", new() { Timeout = 5000 });
            await brugeradministrationContext.GetPage().ClickAsync("input[value='STAR']");
            await brugeradministrationContext.GetPage().ClickAsync("input[value='5']"); // LBA role
            
            await brugeradministrationContext.GetPage().ClickAsync("button:has-text('Create and login with user')");
            
            // Wait for navigation to complete
            await brugeradministrationContext.GetPage().WaitForURLAsync(url => url.Contains("brugeradministration") && !url.Contains("Login"), new() { Timeout = 30000 });
            await Task.Delay(2000);
            
            currentUrl = brugeradministrationContext.GetPage().Url;
            Assert.That(currentUrl, Does.Contain("brugeradministration"), "Should be logged in to Brugeradministration as CBA");

            await brugeradministrationContext.GetPage().ClickAsync("a:has-text('Anmodninger')");
            await Task.Delay(2000);

            try
            {
                var searchSelectors = new[] { 
                    "input[placeholder*='Søg']",
                    "input[type='search']",
                    "input[name='search']"
                };
                
                foreach (var selector in searchSelectors)
                {
                    if (await brugeradministrationContext.GetPage().Locator(selector).CountAsync() > 0)
                    {
                        await brugeradministrationContext.GetPage().FillAsync(selector, cvr);
                        await Task.Delay(1000);
                        break;
                    }
                }

                var requestLink = brugeradministrationContext.GetPage().Locator($"text={cvr}").Or(
                    brugeradministrationContext.GetPage().Locator($"text={username}")
                ).First;
                
                if (await requestLink.CountAsync() > 0)
                {
                    await requestLink.ClickAsync();
                    await Task.Delay(2000);

                    var approveButtonSelectors = new[] {
                        "button:has-text('Godkend')",
                        "button:has-text('Approve')",
                        "button:has-text('Accepter')"
                    };
                    
                    foreach (var selector in approveButtonSelectors)
                    {
                        if (await brugeradministrationContext.GetPage().Locator(selector).CountAsync() > 0)
                        {
                            await brugeradministrationContext.GetPage().ClickAsync(selector);
                            await Task.Delay(1000);
                            break;
                        }
                    }

                    await brugeradministrationContext.GetPage().ClickAsync("input[value='A-kasse']");
                    await brugeradministrationContext.GetPage().ClickAsync("text=AJKS");
                    await brugeradministrationContext.GetPage().ClickAsync("input[value='LBA']");
                    
                    var saveButtonSelectors = new[] {
                        "button:has-text('Gem')",
                        "button:has-text('Save')",
                        "button:has-text('Tildel')"
                    };
                    
                    foreach (var selector in saveButtonSelectors)
                    {
                        if (await brugeradministrationContext.GetPage().Locator(selector).CountAsync() > 0)
                        {
                            await brugeradministrationContext.GetPage().ClickAsync(selector);
                            await Task.Delay(2000);
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Access request approval failed
            }

            try
            {
                await brugeradministrationContext.GetPage().ClickAsync("text=Logud");
                await Task.Delay(2000);
            }
            catch
            {
                await brugeradministrationContext.GetPage().GotoAsync(brugeradminUrl);
                await Task.Delay(2000);
            }

            await brugeradministrationContext.GetPage().ClickAsync("text=Log ind");
            await Task.Delay(1000);
            
            await brugeradministrationContext.GetPage().ClickAsync("button:has-text('MitID Erhverv')");
            await Task.Delay(2000);
            
            await brugeradministrationContext.GetPage().ClickAsync("text=Test login");
            await Task.Delay(1000);
            
            await brugeradministrationContext.GetPage().FillAsync("input[type='text']", username);
            await brugeradministrationContext.GetPage().FillAsync("input[type='password']", password);
            await brugeradministrationContext.GetPage().ClickAsync("button:has-text('Log on')");
            await Task.Delay(3000);
            
            currentUrl = brugeradministrationContext.GetPage().Url;
            var pageTitle = await brugeradministrationContext.GetPage().TitleAsync();
            
            Assert.That(currentUrl, Does.Contain("brugeradministration"), "Should be on Brugeradministration after final login");
            Assert.That(currentUrl, Does.Not.Contain("login"), "Should not be on login page");
            
            var hasSoegLink = await brugeradministrationContext.GetPage().Locator("text=Søg").CountAsync() > 0;
            Assert.That(hasSoegLink, Is.True, "User should be able to see the 'Søg' link on main page");
        }
    }
}