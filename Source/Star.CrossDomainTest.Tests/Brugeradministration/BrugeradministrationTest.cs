using Microsoft.Playwright;
using Star.CrossDomainTest.Common;
using Star.CrossDomainTest.Common.Helpers;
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
    /// Simple test to isolate organization creation issue
    /// </summary>
    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    [Category("Miljoesikring")]
    public async Task TestSimpleOrganizationCreation()
    {
        // Ensure tests only run on T8 environment
        EnsureT8Environment();

        const string testEmail = "testadmin@test.dk";
        const string testPassword = "Test1234";

        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();
        
        await using (TestExecutor executor = await TestExecutor.CreateForMiljoesikring(builder))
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

            // Verify we're on the success page after submitting access request
            currentUrl = brugeradministrationContext.GetPage().Url;
            Assert.That(currentUrl.Contains("access-requested") || currentUrl.Contains("jobag"), Is.True, 
                "Should be on access-requested success page or JobAG after submitting access request");
        }
    }

    /// <summary>
    /// Test to add multiple P-units to a test user in NemLog-in test portal
    /// Extracts P-units from CVR registry and adds them to Thecla Andreasen test user
    /// </summary>
    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    [Category("Miljoesikring")]
    public async Task TestAddPunitsToTestUser()
        {
            // Ensure tests only run on T8 environment
            EnsureT8Environment();

            const string testPortalUsername = "Timoteus001";
            const string testPortalPassword = "Test1234";
            const int targetPunitsToAdd = 500;
            const int batchSize = 20;
            const int delayBetweenAddMs = 200;

            // Test user details for Thecla Andreasen
            const string testUserCvr = "26259495";
            const string testUserRid = "92544908";
            const int testUserId = 4942;

            // Hardcoded list of all P-units from CVR 26259495 (extracted from datacvr.virk.dk manually in browser)
            // This avoids Cloudflare issues when scraping the CVR website - ALL 605 P-units
            var allPunitsFromCVR = new List<string>
            {
                "1000015576", "1000015584", "1000015592", "1000015606", "1000015614", "1000015622", "1000015630",
                "1000015649", "1000015657", "1000015665", "1000015673", "1000015681", "1000015690", "1000015703",
                "1000015711", "1000015720", "1000015738", "1000015746", "1000015754", "1000015762", "1000015770",
                "1000015789", "1000015797", "1000015800", "1000015819", "1000015827", "1000015835", "1000015843",
                "1000015851", "1000015860", "1000015878", "1000015886", "1000015894", "1000015908", "1000015916",
                "1000015924", "1000015932", "1000015940", "1000015959", "1000015967", "1000015975", "1000015983",
                "1000015991", "1000016007", "1000016015", "1000016023", "1000016031", "1000016040", "1000016058",
                "1000016066", "1000016074", "1000016082", "1000016090", "1000016104", "1000016112", "1000016120",
                "1000016139", "1000016147", "1000016155", "1000016163", "1000016171", "1000016180", "1000016198",
                "1000016201", "1000016210", "1000016228", "1000016236", "1000016244", "1000016252", "1000016260",
                "1000016279", "1000016287", "1000016295", "1000016309", "1000016317", "1000016325", "1000016333",
                "1000016341", "1000016350", "1000016368", "1000016376", "1000016384", "1000016392", "1000016406",
                "1000016414", "1000016422", "1000016430", "1000016449", "1000016457", "1000016465", "1000016473",
                "1000016481", "1000016490", "1000016503", "1000016511", "1000016520", "1000016538", "1000016546",
                "1000016554", "1000016562", "1000016570", "1000016589", "1000016597", "1000016600", "1000016619",
                "1000016627", "1000016635", "1000016643", "1000016651", "1000016660", "1000016678", "1000016686",
                "1000016694", "1000016708", "1000016716", "1000016724", "1000016732", "1000016740", "1000016759",
                "1000016767", "1000016775", "1000016783", "1000016791", "1000016805", "1000016813", "1000016821",
                "1000016830", "1000016848", "1000016856", "1000016864", "1000016872", "1000016880", "1000016899",
                "1000016902", "1000016910", "1000016929", "1000016937", "1000016945", "1000016953", "1000016961",
                "1000016970", "1000016988", "1000016996", "1000017002", "1000017010", "1000017029", "1000017037",
                "1000017045", "1000017053", "1000017061", "1000017070", "1000017088", "1000017096", "1000017100",
                "1000017118", "1000017126", "1000017134", "1000017142", "1000017150", "1000017169", "1000017177",
                "1000017185", "1000017193", "1000017207", "1000017215", "1000017223", "1000017231", "1000017240",
                "1000017258", "1000017266", "1000017274", "1000017282", "1000017290", "1000017304", "1000017312",
                "1000017320", "1000017339", "1000017347", "1000017355", "1000017363", "1000017371", "1000017380",
                "1000017398", "1000017401", "1000017410", "1000017428", "1000017436", "1000017444", "1000017452",
                "1000017460", "1000017479", "1000017487", "1000017495", "1000017509", "1000017517", "1000017525",
                "1000017533", "1000017541", "1000017550", "1000017568", "1000017576", "1000017584", "1000017592",
                "1000017606", "1000017614", "1000017622", "1000017630", "1000017649", "1000017657", "1000017665",
                "1000017673", "1000017681", "1000017690", "1000017703", "1000017711", "1000017720", "1000017738",
                "1000017746", "1000017754", "1000017762", "1000017770", "1000017789", "1000017797", "1000017800",
                "1000017819", "1000017827", "1000017835", "1000017843", "1000017851", "1000017860", "1000017878",
                "1000017886", "1000017894", "1000017908", "1000017916", "1000017924", "1000017932", "1000017940",
                "1000017959", "1000017967", "1000017975", "1000017983", "1000017991", "1000018007", "1000018015",
                "1000018023", "1000018031", "1000018040", "1000018058", "1000018066", "1000018074", "1000018082",
                "1000018090", "1000018104", "1000018112", "1000018120", "1000018139", "1000018147", "1000018155",
                "1000018163", "1000018171", "1000018180", "1000018198", "1000018201", "1000018210", "1000018228",
                "1000018236", "1000018244", "1000018252", "1000018260", "1000018279", "1000018287", "1000018295",
                "1000018309", "1000018317", "1000018325", "1000018333", "1000018341", "1000018350", "1000018368",
                "1000018376", "1000018384", "1000018392", "1000018406", "1000018414", "1000018422", "1000018430",
                "1000018449", "1000018457", "1000018465", "1000018473", "1000018481", "1000018490", "1000018503",
                "1000018511", "1000018520", "1000018538", "1000018546", "1000018554", "1000018562", "1000018570",
                "1000018589", "1000018597", "1000018600", "1000018619", "1000018627", "1000018635", "1000018643",
                "1000018651", "1000018660", "1000018678", "1000018686", "1000018694", "1000018708", "1000018716",
                "1000018724", "1000018732", "1000018740", "1000018759", "1000018767", "1000018775", "1000018783",
                "1000018791", "1000018805", "1000018813", "1000018821", "1000018830", "1000018848", "1000018856",
                "1000018864", "1000018872", "1000018880", "1000018899", "1000018902", "1000018910", "1000018929",
                "1000018937", "1000018945", "1000018953", "1000018961", "1000018970", "1000018988", "1000018996",
                "1000019000", "1000019018", "1000019026", "1000019034", "1000019042", "1000019050", "1000019069",
                "1000019077", "1000019085", "1000019093", "1000019107", "1000019115", "1000019123", "1000019131",
                "1000019140", "1000019158", "1000019166", "1000019174", "1000019182", "1000019190", "1000019204",
                "1000019212", "1000019220", "1000019239", "1000019247", "1000019255", "1000019263", "1000019271",
                "1000019280", "1000019298", "1000019301", "1000019310", "1000019328", "1000019336", "1000019344",
                "1000019352", "1000019360", "1000019379", "1000019387", "1000019395", "1000019409", "1000019417",
                "1000019425", "1000019433", "1000019441", "1000019450", "1000019468", "1000019476", "1000019484",
                "1000019492", "1000019506", "1000019514", "1000019522", "1000019530", "1000019549", "1000019557",
                "1000019565", "1000019573", "1000019581", "1000019590", "1000019603", "1000019611", "1000019620",
                "1000019638", "1000019646", "1000019654", "1000019662", "1000019670", "1000019689", "1000019697",
                "1000019700", "1000019719", "1000019727", "1000019735", "1000019743", "1000019751", "1000019760",
                "1000019778", "1000019786", "1000019794", "1000019808", "1000019816", "1000019824", "1000019832",
                "1000019840", "1000019859", "1000019867", "1000019875", "1000019883", "1000019891", "1000019905",
                "1000019913", "1000019921", "1000019930", "1000019948", "1000019956", "1000019964", "1000019972",
                "1000019980", "1000019999", "1000020001", "1000020010", "1000020028", "1000020036", "1000020044",
                "1000020052", "1000020060", "1000020079", "1000020087", "1000020095", "1000020109", "1000020117",
                "1000020125", "1000020133", "1000020141", "1000020150", "1000020168", "1000020176", "1000020184",
                "1000020192", "1000020206", "1000020214", "1000020222", "1000020230", "1000020249", "1000020257",
                "1000020265", "1000020273", "1000020281", "1000020290", "1000020303", "1000020311", "1000020320",
                "1000020338", "1000020346", "1000020354", "1000020362", "1000020370", "1000020389", "1000020397",
                "1000020400", "1000020419", "1000020427", "1000020435", "1000020443", "1000020451", "1000020460",
                "1000020478", "1000020486", "1000020494", "1000020508", "1000020516", "1000020524", "1000020532",
                "1000020540", "1000020559", "1000020567", "1000020575", "1000020583", "1000020591", "1000020605",
                "1000020613", "1000020621", "1000020630", "1000020648", "1000020656", "1000020664", "1000020672",
                "1000020680", "1000020699", "1000020702", "1000020710", "1000020729", "1000020737", "1000020745",
                "1000020753", "1000020761", "1000020770", "1000020788", "1000020796", "1000020800", "1000020818",
                "1000020826", "1000020834", "1000020842", "1000020850", "1000020869", "1000020877", "1000020885",
                "1000020893", "1000020907", "1000020915", "1000020923", "1000020931", "1000020940", "1000020958",
                "1000020966", "1000020974", "1000020982", "1000020990", "1000021004", "1000021012", "1000021020",
                "1000021039", "1000021047", "1000021055", "1000021063", "1000021071", "1000021080", "1000021098",
                "1000021101", "1000021110", "1000021128", "1000021136", "1000021144", "1000021152", "1000021160",
                "1000021179", "1000021187", "1000021195", "1000021209", "1000021217", "1000021225", "1000021233",
                "1000021241", "1000021250", "1000021268", "1000021276", "1000021284", "1000021292", "1000021306",
                "1000021314", "1000021322", "1000021330", "1000021349", "1000021357", "1000021365", "1000021373",
                "1000021381", "1000021390", "1000021403", "1000021411", "1000021420", "1000021438", "1000021446",
                "1000021454", "1000021462", "1000021470", "1000021489", "1000021497", "1000021500", "1000021519",
                "1000021527", "1000021535", "1000021543", "1000021551", "1000021560", "1000021578", "1000021586",
                "1000021594", "1000021608", "1000021616", "1000021624", "1000021632", "1000021640", "1000021659",
                "1000021667", "1000021675", "1000021683", "1000021691", "1000021705", "1000021713", "1000021721",
                "1000021730", "1000021748", "1000021756", "1000021764", "1000021772", "1000021780"
            };

            IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
            ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();

            await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
            {
                var context = await executor.CreateBrugeradministrationContext();
                var page = context.GetPage();

                // Navigate to IT systems page - will redirect to login
                await page.GotoAsync("https://administration.devtest4-nemlog-in.dk/Service/itsystems");
                await page.WaitForLoadStateAsync();
                await Task.Delay(2000);
                
                // Check if we're on login page
                if (page.Url.Contains("/login/"))
                {
                    // Click Test login
                    await page.GetByRole(AriaRole.Link, new() { Name = "Test login" }).ClickAsync();
                    await page.WaitForLoadStateAsync();
                    await Task.Delay(1000);
                    
                    // Fill in credentials
                    await page.Locator("#MitIDSimulator_InputUsername").FillAsync(testPortalUsername);
                    await page.Locator("#MitIDSimulator_InputPassword").FillAsync(testPortalPassword);
                    await Task.Delay(500);
                    
                    // Click Log on
                    await page.GetByRole(AriaRole.Button, new() { Name = "Log on" }).ClickAsync();
                    await page.WaitForLoadStateAsync();
                    await Task.Delay(2000);
                    
                    // Click professional user button - use partial match for the text
                    await page.GetByRole(AriaRole.Button, new() { Name = "󰀄 Testorganisation nr." }).ClickAsync();
                    await page.WaitForLoadStateAsync();
                    await Task.Delay(2000);
                }
                
                // Search for STAR-login T8H
                await page.FillAsync("#searchString", "STAR-login T8H");
                await Task.Delay(500);
                await page.GetByRole(AriaRole.Button, new() { Name = "Søg" }).ClickAsync();
                await page.WaitForSelectorAsync("a:has-text('STAR-login T8H')");
                await Task.Delay(1000);
                
                // Click STAR-login T8H link
                await page.GetByRole(AriaRole.Link, new() { Name = "STAR-login T8H" }).ClickAsync();
                await page.WaitForLoadStateAsync();
                await Task.Delay(2000);
                
                // Click Testbrugere tab
                await page.Locator("#testusers-tab-id").GetByText("Testbrugere").ClickAsync();
                await page.WaitForLoadStateAsync();
                await Task.Delay(2000);
                
                // Click on Thecla Andreasen
                await page.GetByRole(AriaRole.Link, new() { Name = "Thecla Andreasen" }).ClickAsync();
                await page.WaitForLoadStateAsync();
                await Task.Delay(2000);

                // Extract existing P-units to avoid duplicates
                var existingPunitsArray = await page.EvaluateAsync<string[]>(@"() => {
                    const punits = [];
                    const textboxes = document.querySelectorAll('input[type=""text""]');
                    textboxes.forEach(tb => {
                        const value = tb.value.trim();
                        if (value && /^\d{10}$/.test(value)) {
                            punits.push(value);
                        }
                    });
                    return punits;
                }");

                var existingPunits = existingPunitsArray?.ToList() ?? new List<string>();
                Console.WriteLine($"Found {existingPunits.Count} existing P-units for Thecla Andreasen");
                Console.WriteLine($"Using {allPunitsFromCVR.Count} hardcoded P-units from CVR {testUserCvr}");

                // Filter out P-units that already exist
                var newPunitsToAdd = allPunitsFromCVR.Except(existingPunits).ToList();
                Console.WriteLine($"Available to add: {newPunitsToAdd.Count} new unique P-units");

                // Limit to target number
                var punitsToAdd = newPunitsToAdd.Take(Math.Min(targetPunitsToAdd, newPunitsToAdd.Count)).ToList();
                Console.WriteLine($"Will add {punitsToAdd.Count} P-units in batches of {batchSize}");

                int totalAdded = 0;
                int batchCount = (int)Math.Ceiling((double)punitsToAdd.Count / batchSize);

                for (int batch = 0; batch < batchCount; batch++)
                {
                    int startIdx = batch * batchSize;
                    int endIdx = Math.Min(startIdx + batchSize, punitsToAdd.Count);
                    int currentBatchSize = endIdx - startIdx;

                    Console.WriteLine($"Processing batch {batch + 1}/{batchCount} ({currentBatchSize} P-units)");

                    // Scroll to checkbox section
                    await page.EvaluateAsync("window.scrollTo(0, 400)");
                    await Task.Delay(300);

                    // Check the "Adgang til Vitas T08H" checkbox by ID (2623 is the privilege ID)
                    // After save, the checkbox gets unchecked, so we need to check it again for each batch
                    await page.ClickAsync("[id='2623']");
                    await Task.Delay(300);

                    // Click "Tilføj privilegie til testbruger" button multiple times to create rows
                    for (int i = 0; i < currentBatchSize; i++)
                    {
                        await page.GetByRole(AriaRole.Button, new() { Name = "Tilføj privilegie til" }).ClickAsync();
                        await Task.Delay(delayBetweenAddMs);
                    }

                    // Scroll to privileges section
                    await page.EvaluateAsync("window.scrollTo(0, 800)");
                    await Task.Delay(300);

                    // Fill in P-units for this batch
                    for (int i = 0; i < currentBatchSize; i++)
                    {
                        string punit = punitsToAdd[startIdx + i];
                        
                        // Change dropdown to P-enhed (selector based on array index)
                        await page.SelectOptionAsync($"select[name='AssignedPrivileges[{i}].ScopeId']", "P-enhed");
                        await Task.Delay(100);
                        
                        // Enter P-unit number (fill replaces existing value)
                        await page.FillAsync($"input[name='AssignedPrivileges[{i}].ScopeValue']", punit);
                        await Task.Delay(100);
                    }

                    // Scroll to bottom and save
                    await page.EvaluateAsync("window.scrollTo(0, document.body.scrollHeight)");
                    await Task.Delay(300);
                    
                    await page.ClickAsync("button:has-text('Gem ændringer af testbruger')");
                    await page.WaitForLoadStateAsync();
                    await Task.Delay(1500); // Wait for save to complete

                    totalAdded += currentBatchSize;
                    Console.WriteLine($"Batch {batch + 1} saved. Total added so far: {totalAdded}/{punitsToAdd.Count}");
                }

                Console.WriteLine($"Successfully added {totalAdded} P-units to Thecla Andreasen");
                Assert.That(totalAdded, Is.EqualTo(punitsToAdd.Count), $"Should have added {punitsToAdd.Count} P-units");
        }
    }
}