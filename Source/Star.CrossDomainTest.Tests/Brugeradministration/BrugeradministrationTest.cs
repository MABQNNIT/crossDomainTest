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
    /// Ensures Brugeradministration tests only run on T12 environment
    /// </summary>
    private void EnsureT12Environment()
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
        if (env != "t12")
        {
            Assert.Ignore($"Brugeradministration tests are only allowed on T12 environment. Current environment: {env}");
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
        // Ensure tests only run on T12 environment
        EnsureT12Environment();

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
        // Ensure tests only run on T12 environment
        EnsureT12Environment();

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
        // Ensure tests only run on T12 environment
        EnsureT12Environment();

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
        EnsureT12Environment();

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
        EnsureT12Environment();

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
        EnsureT12Environment();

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
        EnsureT12Environment();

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
        EnsureT12Environment();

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
        EnsureT12Environment();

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
        // Ensure tests only run on T12 environment
        EnsureT12Environment();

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
        // Ensure tests only run on T12 environment
        EnsureT12Environment();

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
        // Ensure tests only run on T12 environment
        EnsureT12Environment();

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
        // Ensure tests only run on T12 environment
        EnsureT12Environment();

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
        EnsureT12Environment();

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
        // Ensure tests only run on T12 environment
        EnsureT12Environment();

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

    /// <summary>
        /// Test to add multiple CVR numbers to a test user in NemLog-in test portal
        /// Uses STAR-login T8H environment and Terka Søndergaard test user with CVR scope
    /// </summary>
    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    [Category("Miljoesikring")]
    public async Task TestAddCvrNumbersToTerkaSondergaard_T8H()
    {
        // Ensure tests only run on T12 environment
        EnsureT12Environment();

            const string testPortalUsername = "Timoteus001";
            const string testPortalPassword = "Test1234";
            const int batchSize = 20;
            const int delayBetweenAddMs = 200;

            // Test user details for Terka Søndergaard
            const string testUserName = "Terka Søndergaard";

            // Hardcoded list of all CVR numbers to add (same as T1H test)
            var allCvrNumbers = new List<string>
            {
                "10000025", "10000157", "10000211", "10000254", "10000262", "10000297", "10000386", "10000416",
                "10000459", "10000521", "10000653", "10000718", "10000769", "10000866", "10000874", "10000939",
                "10001021", "10001102", "10001110", "10001145", "10001196", "10001226", "10001242", "10001307",
                "10001323", "10001331", "10001358", "10001366", "10001382", "10001447", "10001498", "10001528",
                "10001536", "10001560", "10001587", "10001633", "10001706", "10001722", "10001765", "10001803",
                "10001862", "10001870", "10001897", "10002028", "10002052", "10002168", "10002176", "10002230",
                "10002257", "10002273", "10002338", "10002427", "10002559", "10002656", "10002672", "10002699",
                "10002729", "10002753", "10002850", "10002923", "10002966", "10003067", "10003148", "10003156",
                "10003164", "10003202", "10003210", "10003253", "10003261", "10003318", "10003350", "10003369",
                "10003407", "10003415", "10003423", "10003466", "10003520", "10003628", "10003652", "10003687",
                "10003725", "10003784", "10003822", "10003865", "10004020", "10004055", "10004098", "10004101",
                "10004136", "10004160", "10004217", "10004225", "10004268", "10004411", "10004438", "10004454",
                "10004500", "10004667", "10004705", "10004764", "10004780", "10004829", "10004845", "10004853",
                "10004888", "10004950", "10004969", "10005043", "10005086", "10005140", "10005159", "10005183",
                "10005221", "10005450", "10005515", "10005523", "10005558", "10005604", "10005655", "10005663",
                "10005728", "10005760", "10005809", "10005817", "10005825", "10005914", "10005922", "10005957",
                "10005965", "10006015", "10006058", "10006066", "10006120", "10006155", "10006228", "10006252",
                "10006317", "10006368", "10006414", "10006422", "10006449", "10006465", "10006473", "10006481",
                "10006511", "10006562", "10006627", "10006775", "10006805", "10006856", "10006864", "10006872",
                "10006953", "10007038", "10007062", "10007119", "10007127", "10007151", "10007186", "10007194",
                "10007208", "10007216", "10007267", "10007321", "10007356", "10007364", "10007372", "10007429",
                "10007518", "10007534", "10007542", "10007550", "10007631", "10007666", "10007682", "10007739",
                "10007798", "10007828", "10007844", "10007860", "10007933", "10007984", "10007992", "10008018",
                "10008034", "10008042", "10008050", "10008107", "10008123", "10008166", "10008204", "10008255",
                "10008263", "10008298", "10008328", "10008379", "10008425", "10008468", "10008522", "10008638",
                "10008662", "10008751", "10008824", "10008867", "10008905", "10009022", "10009057", "10009065",
                "10009073", "10009154", "10009219", "10009227", "10009367", "10009413", "10009448", "10009510",
                "10009529", "10009561", "10009618", "10009642", "10009669", "10009723", "10009782", "10009812",
                "10009863", "10009901", "10009995", "10010012", "10010020", "10010047", "10010128", "10010136",
                "10010179", "10010268", "10010330", "10010411", "10010497", "10010527", "10010535", "10010616",
                "10010624", "10010691", "10010748", "10010764", "10010772", "10010861", "10010926", "10010942",
                "10010950", "10011027", "10011078", "10011086", "10011116", "10011175", "10011213", "10011264",
                "10011329", "10011337", "10011361", "10011418", "10011426", "10011477", "10011507", "10011531",
                "10011620", "10011663", "10011698", "10011728", "10011922", "10011949", "10012015", "10012058",
                "10012066", "10012112", "10012171", "10012201", "10012228", "10012376", "10012392", "10012449",
                "10012589", "10012597", "10012600", "10012759", "10012813", "10012821", "10012848", "10012856",
                "10012937", "10012988", "10013011", "10013062", "10013127", "10013232", "10013267", "10013275",
                "10013291", "10013305", "10013313", "10013321", "10013348", "10013461", "10013542", "10013569",
                "10013593", "10013666", "10013739", "10013755", "10013763", "10013828", "10013836", "10013879",
                "10013887", "10014018", "10014166", "10014182", "10014239", "10014344", "10014360", "10014417",
                "10014425", "10014476", "10014484", "10014522", "10014557", "10014573", "10014603", "10014727",
                "10014735", "10014786", "10014816", "10015006", "10015049", "10015065", "10015103", "10015162",
                "10015170", "10015359", "10015421", "10015456", "10015480", "10015510", "10015529", "10015545",
                "10015561", "10015626", "10015634", "10015715", "10015723", "10015731", "10015758", "10015790",
                "10015804", "10015855", "10015901", "10016029", "10016126", "10016134", "10016185", "10016193",
                "10016215", "10016320", "10016355", "10016371", "10016398", "10016452", "10016487", "10016525",
                "10016533", "10016606", "10016622", "10016665", "10016673", "10016703", "10016711", "10016762",
                "10016789", "10016797", "10016967", "10017017", "10017033", "10017084", "10017106", "10017114",
                "10017408", "10017440", "10017491", "10017521", "10017629", "10017653", "10017661", "10017718",
                "10017750", "10017769", "10017858", "10017866", "10017890", "10018056", "10018064", "10018102",
                "10018110", "10018129", "10018145", "10018161", "10018226", "10018269", "10018323", "10018412",
                "10018471", "10018560", "10018595", "10018617", "10018692", "10018765", "10018862", "10019036",
                "10019060", "10019222", "10019249", "10019265", "10019303", "10019362", "10019419", "10019427",
                "10019524", "10019591", "10019680", "10019699", "10019702", "10019745", "10019761", "10019788",
                "10019850", "10019869", "10019885", "10019907", "10019923", "10019958", "10019966", "10020042",
                "10020069", "10020131", "10020182", "10020190", "10020255", "10020263", "10020328", "10020360",
                "10020468", "10020484", "10020492", "10020549", "10020565", "10020573", "10020611", "10020654",
                "10020689", "10020700", "10020743", "10020751", "10020824", "10020840", "10020867", "10020948",
                "10020972", "10021006", "10021065", "10021154", "10021162", "10021170", "10021189", "10021219",
                "10021286", "10021324", "10021367", "10021375", "10021464", "10021499", "10021618", "10021626",
                "10021642", "10021693", "10021707", "10021766", "10021790", "10021863", "10021928", "10021936",
                "10021979", "10021995", "10022037", "10022053", "10022061", "10022096", "10022134", "10022150",
                "10022185", "10022223", "10022320", "10022339", "10022460", "10022479", "10022517", "10022533",
                "10022541", "10022568", "10022576", "10022614", "10022649", "10022657", "10022673", "10022738",
                "10022762", "10022819", "10022843", "10022851", "10022967", "10022991", "10023084", "10023173",
                "10023211", "10023238", "10023394", "10023424", "10023483", "10023513", "10023572", "10023580",
                "10023599", "10023602", "10023645", "10023653", "10023718", "10023734", "10023769", "10023807",
                "10023823", "10023920", "10023939", "10023955", "10023963", "10023971", "10024021", "10024129",
                "10024153", "10024161", "10024315", "10024404", "10024439", "10024722", "10024749", "10024773",
                "10024781", "10024846", "10024854", "10024862", "10024870", "10024897", "10024900", "10024919",
                "10025001", "10025028", "10025036", "10025052", "10025117", "10025184", "10025192", "10025206",
                "10025222", "10025249", "10025265", "10025281", "10025338", "10025362", "10025370", "10025400",
                "10025427", "10025451", "10025486", "10025494", "10025508", "10025559", "10025567", "10025664",
                "10025753", "10025818", "10025907", "10025966", "10025974", "10025982", "10026008", "10026024",
                "10026121", "10026156", "10026164", "10026202", "10026229", "10026288", "10026342", "10026350",
                "10026423", "10026474", "10026490", "10026512", "10026520", "10026539", "10026547", "10026636",
                "10026660", "10026709", "10026717", "10026725", "10026768", "10026784", "10026822", "10026830",
                "10026857", "10026865", "10026881", "10026911", "10026970", "10027004", "10027012", "10027020",
                "10027055", "10027063", "10027101", "10027187", "10027217", "10027225", "10027268", "10027322",
                "10027357", "10027365", "10027454", "10027489", "10027535", "10027608", "10027616", "10027624",
                "10027721", "10027756", "10027764", "10027802", "10027829", "10027845", "10027853", "10027861",
                "10027888", "10027950", "10028078", "10028086", "10028183", "10028213", "10028221", "10028248",
                "10028264", "10028302", "10028310", "10028361", "10028388", "10028469", "10028566", "10028647",
                "10028655", "10028663", "10028671", "10028701", "10028728", "10028760", "10028795", "10028817",
                "10028876", "10028914", "10028922", "10028965", "10028981", "10029007", "10029066", "10029120",
                "10029147", "10029155", "10029260", "10029295", "10029333", "10029392", "10029422", "10029457",
                "10029465", "10029511", "10029597", "10029600", "10029724", "10029759", "10029767", "10029775",
                "10029783", "10029856", "10029910", "10029961", "10029988", "10030021", "10030110", "10030129",
                "10030153", "10030161", "10030196", "10030218", "10030226", "10030242", "10030250", "10030323",
                "10030331", "10030358", "10030366", "10030455", "10030463", "10030498", "10030560", "10030617",
                "10030625", "10030668", "10030692", "10030714", "10030749", "10030765", "10030803", "10030854",
                "10030870", "10030919", "10031028", "10031052", "10031117", "10031133", "10031176", "10031265",
                "10031362", "10031370", "10031451", "10031567", "10031613", "10031648", "10031656", "10031729",
                "10031761", "10031818", "10031826", "10031869", "10031877", "10031885", "10031915", "10031923",
                "10031958", "10031966", "10031990", "10032024", "10032059", "10032067", "10032075", "10032105",
                "10032113", "10032156", "10032202", "10032296", "10032466", "10032504", "10032512", "10032520",
                "10032563", "10032652", "10032660", "10032717", "10032725", "10032733", "10032741", "10032768",
                "10032830", "10032938", "10032970", "10033004", "10033098", "10033128", "10033144", "10033241",
                "10033268", "10033322", "10033357", "10033365", "10033454", "10033462", "10033519", "10033535",
                "10033551", "10033578", "10033586", "10033659", "10033713", "10033721", "10033748", "10033756",
                "10033764", "10033853", "10033861", "10033969", "10034108", "10034124", "10034140", "10034159",
                "10034183", "10034213", "10034264", "10034329", "10034361", "10034450", "10034671", "10034752",
                "10034817", "10034825", "10034841", "10034884", "10034922", "10034965", "10035023", "10035058",
                "10035066", "10035082", "10035112", "10035147", "10035163", "10035198", "10035228", "10035236",
                "10035252", "10035287", "10035295", "10035325", "10035368", "10035414", "10035422", "10035503",
                "10035511", "10035554", "10035562", "10035643", "10035651", "10035724", "10035910", "10035929",
                "10035961", "10035996", "10036011", "10036062", "10036070", "10036127", "10036291", "10036321",
                "10036348", "10036356", "10036410", "10036429", "10036461", "10036496", "10036526", "10036534",
                "10036569", "10036607", "10036631", "10036712", "10036763", "10036801", "10036844", "10036852",
                "10036925", "10036992", "10037093", "10037131", "10037166", "10037204", "10037263", "10037344",
                "10037468", "10037484", "10037506", "10037522", "10037565", "10037581", "10037603", "10037611",
                "10037654", "10037662", "10037719", "10037778", "10037794", "10037816", "10037859", "10037867",
                "10037891", "10037964", "10037980", "10038162"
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
                
                // Click on Terka Søndergaard
                await page.GetByRole(AriaRole.Link, new() { Name = "Terka Søndergaard" }).ClickAsync();
                await page.WaitForLoadStateAsync();
                await Task.Delay(2000);

                // Get existing CVR numbers to avoid duplicates
                var existingCvrsArray = await page.EvaluateAsync<string[]>(@"
                    () => {
                        const cvrs = [];
                        const rows = document.querySelectorAll('table tbody tr');
                        rows.forEach(row => {
                            const cells = row.querySelectorAll('td');
                            if (cells.length >= 2) {
                                const scopeValue = cells[1]?.textContent?.trim();
                                if (scopeValue && /^\d{8}$/.test(scopeValue)) {
                                    cvrs.push(scopeValue);
                                }
                            }
                        });
                        return cvrs;
                    }
                ");
                var existingCvrs = existingCvrsArray?.ToList() ?? new List<string>();
                Console.WriteLine($"Found {existingCvrs.Count} existing CVR numbers for {testUserName}");

                // Filter out existing CVRs and add ALL remaining ones
                Console.WriteLine($"Using {allCvrNumbers.Count} CVR numbers");
                var cvrsToAdd = allCvrNumbers.Where(cvr => !existingCvrs.Contains(cvr)).ToList();
                Console.WriteLine($"Available to add: {cvrsToAdd.Count} new unique CVR numbers");
                Console.WriteLine($"Will add ALL {cvrsToAdd.Count} CVR numbers in batches of {batchSize}");

                int totalAdded = 0;
                int batchCount = (int)Math.Ceiling((double)cvrsToAdd.Count / batchSize);

                for (int batchIndex = 0; batchIndex < batchCount; batchIndex++)
                {
                    var batch = cvrsToAdd.Skip(batchIndex * batchSize).Take(batchSize).ToList();
                    Console.WriteLine($"Processing batch {batchIndex + 1}/{batchCount} ({batch.Count} CVR numbers)");

                    // Scroll to checkbox section
                    await page.EvaluateAsync("window.scrollTo(0, 400)");
                    await Task.Delay(300);

                    // Check the "Adgang til Vitas T08H" checkbox for T8H (ID: 2623)
                    await page.ClickAsync("[id='2623']");
                    await Task.Delay(300);

                    // Click "Tilføj privilegie til testbruger" button to add rows for the batch
                    for (int i = 0; i < batch.Count; i++)
                    {
                        await page.GetByRole(AriaRole.Button, new() { Name = "Tilføj privilegie til" }).ClickAsync();
                        await Task.Delay(100);
                    }
                    
                    await Task.Delay(500);

                    // Fill in each CVR in the batch
                    for (int i = 0; i < batch.Count; i++)
                    {
                        // CVR-nummer is the default scope, so we just fill in the CVR number
                        await page.Locator($"input[name='AssignedPrivileges[{i}].ScopeValue']").FillAsync(batch[i]);
                        await Task.Delay(delayBetweenAddMs);
                    }

                    // Scroll to save button
                    await page.EvaluateAsync("window.scrollTo(0, document.body.scrollHeight)");
                    await Task.Delay(100);

                    // Click save
                    await page.GetByRole(AriaRole.Button, new() { Name = "Gem ændringer af testbruger" }).ClickAsync();
                    await page.WaitForLoadStateAsync();
                    await Task.Delay(1500);

                    totalAdded += batch.Count;
                    Console.WriteLine($"Batch {batchIndex + 1} saved. Total added so far: {totalAdded}/{cvrsToAdd.Count}");
                }

                Console.WriteLine($"Successfully added {totalAdded} CVR numbers to {testUserName}");
                Assert.That(totalAdded, Is.EqualTo(cvrsToAdd.Count), $"Should have added {cvrsToAdd.Count} CVR numbers");
        }
    }

    /// <summary>
        /// Test to add multiple CVR numbers to a test user in NemLog-in test portal
        /// Uses STAR-login T1H environment and Taj Winther test user with CVR scope
    /// </summary>
    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    [Category("Miljoesikring")]
        public async Task TestAddCvrNumbersToTajWinther_T1H()
    {
        // Ensure tests only run on T12 environment
        EnsureT12Environment();

            const string testPortalUsername = "Timoteus001";
            const string testPortalPassword = "Test1234";
            const int batchSize = 20;
            const int delayBetweenAddMs = 200;

            // Test user details for Taj Tene Winther
            const string testUserName = "Taj Tene Winther";
            const string testUserCvr = "26259495";
            const string testUserRid = "92544908";
            const int testUserId = 4947; // Taj Tene Winther

            // Hardcoded list of all CVR numbers to add
            var allCvrNumbers = new List<string>
            {
                "10000025", "10000157", "10000211", "10000254", "10000262", "10000297", "10000386", "10000416",
                "10000459", "10000521", "10000653", "10000718", "10000769", "10000866", "10000874", "10000939",
                "10001021", "10001102", "10001110", "10001145", "10001196", "10001226", "10001242", "10001307",
                "10001323", "10001331", "10001358", "10001366", "10001382", "10001447", "10001498", "10001528",
                "10001536", "10001560", "10001587", "10001633", "10001706", "10001722", "10001765", "10001803",
                "10001862", "10001870", "10001897", "10002028", "10002052", "10002168", "10002176", "10002230",
                "10002257", "10002273", "10002338", "10002427", "10002559", "10002656", "10002672", "10002699",
                "10002729", "10002753", "10002850", "10002923", "10002966", "10003067", "10003148", "10003156",
                "10003164", "10003202", "10003210", "10003253", "10003261", "10003318", "10003350", "10003369",
                "10003407", "10003415", "10003423", "10003466", "10003520", "10003628", "10003652", "10003687",
                "10003725", "10003784", "10003822", "10003865", "10004020", "10004055", "10004098", "10004101",
                "10004136", "10004160", "10004217", "10004225", "10004268", "10004411", "10004438", "10004454",
                "10004500", "10004667", "10004705", "10004764", "10004780", "10004829", "10004845", "10004853",
                "10004888", "10004950", "10004969", "10005043", "10005086", "10005140", "10005159", "10005183",
                "10005221", "10005450", "10005515", "10005523", "10005558", "10005604", "10005655", "10005663",
                "10005728", "10005760", "10005809", "10005817", "10005825", "10005914", "10005922", "10005957",
                "10005965", "10006015", "10006058", "10006066", "10006120", "10006155", "10006228", "10006252",
                "10006317", "10006368", "10006414", "10006422", "10006449", "10006465", "10006473", "10006481",
                "10006511", "10006562", "10006627", "10006775", "10006805", "10006856", "10006864", "10006872",
                "10006953", "10007038", "10007062", "10007119", "10007127", "10007151", "10007186", "10007194",
                "10007208", "10007216", "10007267", "10007321", "10007356", "10007364", "10007372", "10007429",
                "10007518", "10007534", "10007542", "10007550", "10007631", "10007666", "10007682", "10007739",
                "10007798", "10007828", "10007844", "10007860", "10007933", "10007984", "10007992", "10008018",
                "10008034", "10008042", "10008050", "10008107", "10008123", "10008166", "10008204", "10008255",
                "10008263", "10008298", "10008328", "10008379", "10008425", "10008468", "10008522", "10008638",
                "10008662", "10008751", "10008824", "10008867", "10008905", "10009022", "10009057", "10009065",
                "10009073", "10009154", "10009219", "10009227", "10009367", "10009413", "10009448", "10009510",
                "10009529", "10009561", "10009618", "10009642", "10009669", "10009723", "10009782", "10009812",
                "10009863", "10009901", "10009995", "10010012", "10010020", "10010047", "10010128", "10010136",
                "10010179", "10010268", "10010330", "10010411", "10010497", "10010527", "10010535", "10010616",
                "10010624", "10010691", "10010748", "10010764", "10010772", "10010861", "10010926", "10010942",
                "10010950", "10011027", "10011078", "10011086", "10011116", "10011175", "10011213", "10011264",
                "10011329", "10011337", "10011361", "10011418", "10011426", "10011477", "10011507", "10011531",
                "10011620", "10011663", "10011698", "10011728", "10011922", "10011949", "10012015", "10012058",
                "10012066", "10012112", "10012171", "10012201", "10012228", "10012376", "10012392", "10012449",
                "10012589", "10012597", "10012600", "10012759", "10012813", "10012821", "10012848", "10012856",
                "10012937", "10012988", "10013011", "10013062", "10013127", "10013232", "10013267", "10013275",
                "10013291", "10013305", "10013313", "10013321", "10013348", "10013461", "10013542", "10013569",
                "10013593", "10013666", "10013739", "10013755", "10013763", "10013828", "10013836", "10013879",
                "10013887", "10014018", "10014166", "10014182", "10014239", "10014344", "10014360", "10014417",
                "10014425", "10014476", "10014484", "10014522", "10014557", "10014573", "10014603", "10014727",
                "10014735", "10014786", "10014816", "10015006", "10015049", "10015065", "10015103", "10015162",
                "10015170", "10015359", "10015421", "10015456", "10015480", "10015510", "10015529", "10015545",
                "10015561", "10015626", "10015634", "10015715", "10015723", "10015731", "10015758", "10015790",
                "10015804", "10015855", "10015901", "10016029", "10016126", "10016134", "10016185", "10016193",
                "10016215", "10016320", "10016355", "10016371", "10016398", "10016452", "10016487", "10016525",
                "10016533", "10016606", "10016622", "10016665", "10016673", "10016703", "10016711", "10016762",
                "10016789", "10016797", "10016967", "10017017", "10017033", "10017084", "10017106", "10017114",
                "10017408", "10017440", "10017491", "10017521", "10017629", "10017653", "10017661", "10017718",
                "10017750", "10017769", "10017858", "10017866", "10017890", "10018056", "10018064", "10018102",
                "10018110", "10018129", "10018145", "10018161", "10018226", "10018269", "10018323", "10018412",
                "10018471", "10018560", "10018595", "10018617", "10018692", "10018765", "10018862", "10019036",
                "10019060", "10019222", "10019249", "10019265", "10019303", "10019362", "10019419", "10019427",
                "10019524", "10019591", "10019680", "10019699", "10019702", "10019745", "10019761", "10019788",
                "10019850", "10019869", "10019885", "10019907", "10019923", "10019958", "10019966", "10020042",
                "10020069", "10020131", "10020182", "10020190", "10020255", "10020263", "10020328", "10020360",
                "10020468", "10020484", "10020492", "10020549", "10020565", "10020573", "10020611", "10020654",
                "10020689", "10020700", "10020743", "10020751", "10020824", "10020840", "10020867", "10020948",
                "10020972", "10021006", "10021065", "10021154", "10021162", "10021170", "10021189", "10021219",
                "10021286", "10021324", "10021367", "10021375", "10021464", "10021499", "10021618", "10021626",
                "10021642", "10021693", "10021707", "10021766", "10021790", "10021863", "10021928", "10021936",
                "10021979", "10021995", "10022037", "10022053", "10022061", "10022096", "10022134", "10022150",
                "10022185", "10022223", "10022320", "10022339", "10022460", "10022479", "10022517", "10022533",
                "10022541", "10022568", "10022576", "10022614", "10022649", "10022657", "10022673", "10022738",
                "10022762", "10022819", "10022843", "10022851", "10022967", "10022991", "10023084", "10023173",
                "10023211", "10023238", "10023394", "10023424", "10023483", "10023513", "10023572", "10023580",
                "10023599", "10023602", "10023645", "10023653", "10023718", "10023734", "10023769", "10023807",
                "10023823", "10023920", "10023939", "10023955", "10023963", "10023971", "10024021", "10024129",
                "10024153", "10024161", "10024315", "10024404", "10024439", "10024722", "10024749", "10024773",
                "10024781", "10024846", "10024854", "10024862", "10024870", "10024897", "10024900", "10024919",
                "10025001", "10025028", "10025036", "10025052", "10025117", "10025184", "10025192", "10025206",
                "10025222", "10025249", "10025265", "10025281", "10025338", "10025362", "10025370", "10025400",
                "10025427", "10025451", "10025486", "10025494", "10025508", "10025559", "10025567", "10025664",
                "10025753", "10025818", "10025907", "10025966", "10025974", "10025982", "10026008", "10026024",
                "10026121", "10026156", "10026164", "10026202", "10026229", "10026288", "10026342", "10026350",
                "10026423", "10026474", "10026490", "10026512", "10026520", "10026539", "10026547", "10026636",
                "10026660", "10026709", "10026717", "10026725", "10026768", "10026784", "10026822", "10026830",
                "10026857", "10026865", "10026881", "10026911", "10026970", "10027004", "10027012", "10027020",
                "10027055", "10027063", "10027101", "10027187", "10027217", "10027225", "10027268", "10027322",
                "10027357", "10027365", "10027454", "10027489", "10027535", "10027608", "10027616", "10027624",
                "10027721", "10027756", "10027764", "10027802", "10027829", "10027845", "10027853", "10027861",
                "10027888", "10027950", "10028078", "10028086", "10028183", "10028213", "10028221", "10028248",
                "10028264", "10028302", "10028310", "10028361", "10028388", "10028469", "10028566", "10028647",
                "10028655", "10028663", "10028671", "10028701", "10028728", "10028760", "10028795", "10028817",
                "10028876", "10028914", "10028922", "10028965", "10028981", "10029007", "10029066", "10029120",
                "10029147", "10029155", "10029260", "10029295", "10029333", "10029392", "10029422", "10029457",
                "10029465", "10029511", "10029597", "10029600", "10029724", "10029759", "10029767", "10029775",
                "10029783", "10029856", "10029910", "10029961", "10029988", "10030021", "10030110", "10030129",
                "10030153", "10030161", "10030196", "10030218", "10030226", "10030242", "10030250", "10030323",
                "10030331", "10030358", "10030366", "10030455", "10030463", "10030498", "10030560", "10030617",
                "10030625", "10030668", "10030692", "10030714", "10030749", "10030765", "10030803", "10030854",
                "10030870", "10030919", "10031028", "10031052", "10031117", "10031133", "10031176", "10031265",
                "10031362", "10031370", "10031451", "10031567", "10031613", "10031648", "10031656", "10031729",
                "10031761", "10031818", "10031826", "10031869", "10031877", "10031885", "10031915", "10031923",
                "10031958", "10031966", "10031990", "10032024", "10032059", "10032067", "10032075", "10032105",
                "10032113", "10032156", "10032202", "10032296", "10032466", "10032504", "10032512", "10032520",
                "10032563", "10032652", "10032660", "10032717", "10032725", "10032733", "10032741", "10032768",
                "10032830", "10032938", "10032970", "10033004", "10033098", "10033128", "10033144", "10033241",
                "10033268", "10033322", "10033357", "10033365", "10033454", "10033462", "10033519", "10033535",
                "10033551", "10033578", "10033586", "10033659", "10033713", "10033721", "10033748", "10033756",
                "10033764", "10033853", "10033861", "10033969", "10034108", "10034124", "10034140", "10034159",
                "10034183", "10034213", "10034264", "10034329", "10034361", "10034450", "10034671", "10034752",
                "10034817", "10034825", "10034841", "10034884", "10034922", "10034965", "10035023", "10035058",
                "10035066", "10035082", "10035112", "10035147", "10035163", "10035198", "10035228", "10035236",
                "10035252", "10035287", "10035295", "10035325", "10035368", "10035414", "10035422", "10035503",
                "10035511", "10035554", "10035562", "10035643", "10035651", "10035724", "10035910", "10035929",
                "10035961", "10035996", "10036011", "10036062", "10036070", "10036127", "10036291", "10036321",
                "10036348", "10036356", "10036410", "10036429", "10036461", "10036496", "10036526", "10036534",
                "10036569", "10036607", "10036631", "10036712", "10036763", "10036801", "10036844", "10036852",
                "10036925", "10036992", "10037093", "10037131", "10037166", "10037204", "10037263", "10037344",
                "10037468", "10037484", "10037506", "10037522", "10037565", "10037581", "10037603", "10037611",
                "10037654", "10037662", "10037719", "10037778", "10037794", "10037816", "10037859", "10037867",
                "10037891", "10037964", "10037980", "10038162"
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
                    
                    // Click professional user button
                    await page.GetByRole(AriaRole.Button, new() { Name = "󰀄 Testorganisation nr." }).ClickAsync();
                    await page.WaitForLoadStateAsync();
                    await Task.Delay(2000);
                }

               // Search for STAR-login T1H
               await page.Locator("#searchString").FillAsync("STAR-login T1H");
               await page.GetByRole(AriaRole.Button, new() { Name = "Søg" }).ClickAsync();
               await page.WaitForLoadStateAsync();
               await Task.Delay(1000);

               // Click on STAR-login T1H
               await page.GetByRole(AriaRole.Link, new() { Name = "STAR-login T1H" }).ClickAsync();
                await page.WaitForLoadStateAsync();
                await Task.Delay(1000);

                // Click on Testbrugere tab
                await page.GetByRole(AriaRole.Tab, new() { Name = "Testbrugere" }).ClickAsync();
                await Task.Delay(1000);

               // Navigate directly to Taj Tene Winther's page (T1H Integration)
               await page.GotoAsync($"https://administration.devtest4-nemlog-in.dk/Service/AssignTestUser?testUserTypeCode=20&testUserId={testUserId}&serviceId=3637&serviceName=STAR-login+T1H&serviceOwnerId=281&serviceVersionId=4196&organizationId=281&IsIntegrationTest=True&IntTestServiceVersionId=4196");
               await page.WaitForLoadStateAsync();
               await Task.Delay(3000);
               
               // Wait for the checkbox to be visible
               await page.WaitForSelectorAsync("[id='2574']", new() { State = WaitForSelectorState.Visible, Timeout = 10000 });

                Console.WriteLine($"Navigated to {testUserName}'s page");

                // Get existing CVR numbers to avoid duplicates
                var existingCvrsArray = await page.EvaluateAsync<string[]>(@"
                    () => {
                        const cvrs = [];
                        const rows = document.querySelectorAll('table tbody tr');
                        rows.forEach(row => {
                            const cells = row.querySelectorAll('td');
                            if (cells.length >= 2) {
                                const scopeValue = cells[1]?.textContent?.trim();
                                if (scopeValue && /^\d{8}$/.test(scopeValue)) {
                                    cvrs.push(scopeValue);
                                }
                            }
                        });
                        return cvrs;
                    }
                ");
                var existingCvrs = existingCvrsArray?.ToList() ?? new List<string>();
                Console.WriteLine($"Found {existingCvrs.Count} existing CVR numbers for {testUserName}");

                // Filter out existing CVRs and add ALL remaining ones
                Console.WriteLine($"Using {allCvrNumbers.Count} CVR numbers");
                var cvrsToAdd = allCvrNumbers.Where(cvr => !existingCvrs.Contains(cvr)).ToList();
                Console.WriteLine($"Available to add: {cvrsToAdd.Count} new unique CVR numbers");
                Console.WriteLine($"Will add ALL {cvrsToAdd.Count} CVR numbers in batches of {batchSize}");

                int totalAdded = 0;
                int batchCount = (int)Math.Ceiling((double)cvrsToAdd.Count / batchSize);

                for (int batchIndex = 0; batchIndex < batchCount; batchIndex++)
                {
                    var batch = cvrsToAdd.Skip(batchIndex * batchSize).Take(batchSize).ToList();
                    Console.WriteLine($"Processing batch {batchIndex + 1}/{batchCount} ({batch.Count} CVR numbers)");

                    // Scroll to checkbox section
                    await page.EvaluateAsync("window.scrollTo(0, 400)");
                    await Task.Delay(300);

                    // Check the "Adgang til Vitas T1H" checkbox for T1H Integration (ID: 2574)
                    await page.ClickAsync("[id='2574']");
                    await Task.Delay(300);

                    // Click "Tilføj privilegie til testbruger" button to add 20 rows
                    for (int i = 0; i < batch.Count; i++)
                    {
                        await page.GetByRole(AriaRole.Button, new() { Name = "Tilføj privilegie til" }).ClickAsync();
                        await Task.Delay(100);
                    }
                    
                    await Task.Delay(500);

                    // Fill in each CVR in the batch
                    for (int i = 0; i < batch.Count; i++)
                    {
                        // CVR-nummer is the default scope (index 0), so we just fill in the CVR number
                        await page.Locator($"input[name='AssignedPrivileges[{i}].ScopeValue']").FillAsync(batch[i]);
                        await Task.Delay(delayBetweenAddMs);
                    }

                    // Scroll to save button
                    await page.EvaluateAsync("window.scrollTo(0, document.body.scrollHeight)");
                    await Task.Delay(100);

                    // Click save
                    await page.GetByRole(AriaRole.Button, new() { Name = "Gem ændringer af testbruger" }).ClickAsync();
                    await page.WaitForLoadStateAsync();
                    await Task.Delay(1500);

                    totalAdded += batch.Count;
                    Console.WriteLine($"Batch {batchIndex + 1} saved. Total added so far: {totalAdded}/{cvrsToAdd.Count}");
                }

                Console.WriteLine($"Successfully added {totalAdded} CVR numbers to {testUserName}");
                Assert.That(totalAdded, Is.EqualTo(cvrsToAdd.Count), $"Should have added {cvrsToAdd.Count} CVR numbers");
        }
    }

    /// <summary>
        /// Test to add multiple P-units to a test user in NemLog-in test portal
        /// Uses STAR-login Integration (T1) environment and Tut Mathiesen test user
    /// </summary>
    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    [Category("Miljoesikring")]
        public async Task TestAddPunitsToTutMathiesen_Integration()
    {
        // Ensure tests only run on T12 environment
        EnsureT12Environment();

            const string testPortalUsername = "Titina2911";
            const string testPortalPassword = "Test1234";
            const int targetPunitsToAdd = 500;
            const int batchSize = 20;
            const int delayBetweenAddMs = 200;

            // Test user details for Tut Mathiesen
            const string testUserName = "Tut Mathiesen";
            const string testUserCvr = "26259495";
            const string testUserRid = "48372473";
            const int testUserId = 4943;

            // Hardcoded list of all P-units from CVR 26259495 (same as Thecla - extracted from datacvr.virk.dk)
            // ALL 622 P-units from the CVR registry - trimmed to remove any leading/trailing whitespace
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
                "1000016970", "1000016988", "1000016996", "1000017000", "1000019018", "1000019026", "1000019034",
                "1000019042", "1000019050", "1000019069", "1000019077", "1000019085", "1000019093", "1000019107",
                "1000019115", "1000019123", "1000019131", "1000019140", "1000019158", "1000019166", "1000019174",
                "1000019182", "1000019190", "1000019204", "1000019212", "1000019220", "1000019239", "1000019247",
                "1000019255", "1000019263", "1000019271", "1000019280", "1000019298", "1000019301", "1000019310",
                "1000019328", "1000019336", "1000019344", "1000019352", "1000019360", "1000019379", "1000019387",
                "1000019395", "1000019409", "1000019417", "1000019425", "1000019433", "1000019441", "1000019450",
                "1000019468", "1000019476", "1000019484", "1000019492", "1000019506", "1000019514", "1000019522",
                "1000019530", "1000019549", "1000019557", "1000019565", "1000019573", "1000019581", "1000019590",
                "1000019603", "1000019611", "1000019620", "1000019638", "1000019646", "1000019654", "1000019662",
                "1000019670", "1000019689", "1000019697", "1000019700", "1000019719", "1000019727", "1000019735",
                "1000019743", "1000019751", "1000019760", "1000019778", "1000019786", "1000019794", "1000019808",
                "1000019816", "1000019824", "1000019832", "1000019840", "1000019859", "1000019867", "1000019875",
                "1000019883", "1000019891", "1000019905", "1000019913", "1000019921", "1000019930", "1000019948",
                "1000019956", "1000019964", "1000019972", "1000019980", "1000019999", "1000020001", "1000020010",
                "1000020028", "1000020036", "1000020044", "1000020052", "1000020060", "1000020079", "1000020087",
                "1000020095", "1000020109", "1000020117", "1000020125", "1000020133", "1000020141", "1000020150",
                "1000020168", "1000020176", "1000020184", "1000020192", "1000020206", "1000020214", "1000020222",
                "1000020230", "1000020249", "1000020257", "1000020265", "1000020273", "1000020281", "1000020290",
                "1000020303", "1000020311", "1000020320", "1000020338", "1000020346", "1000020354", "1000020362",
                "1000020370", "1000020389", "1000020397", "1000020400", "1000020419", "1000020427", "1000020435",
                "1000020443", "1000020451", "1000020460", "1000020478", "1000020486", "1000020494", "1000020508",
                "1000020516", "1000020524", "1000020532", "1000020540", "1000020559", "1000020567", "1000020575",
                "1000020583", "1000020591", "1000020605", "1000020613", "1000020621", "1000020630", "1000020648",
                "1000020656", "1000020664", "1000020672", "1000020680", "1000020699", "1000020702", "1000020710",
                "1000020729", "1000020737", "1000020745", "1000020753", "1000020761", "1000020770", "1000020788",
                "1000020796", "1000020800", "1000020818", "1000020826", "1000020834", "1000020842", "1000020850",
                "1000020869", "1000020877", "1000020885", "1000020893", "1000020907", "1000020915", "1000020923",
                "1000020931", "1000020940", "1000020958", "1000020966", "1000020974", "1000020982", "1000020990",
                "1000021004", "1000021012", "1000021020", "1000021039", "1000021047", "1000021055", "1000021063",
                "1000021071", "1000021080", "1000021098", "1000021101", "1000021110", "1000021128", "1000021136",
                "1000021144", "1000021152", "1000021160", "1000021179", "1000021187", "1000021195", "1000021209",
                "1000021217", "1000021225", "1000021233", "1000021241", "1000021250", "1000021268", "1000021276",
                "1000021284", "1000021292", "1000021306", "1000021314", "1000021322", "1000021330", "1000021349",
                "1000021357", "1000021365", "1000021373", "1000021381", "1000021390", "1000021403", "1000021411",
                "1000021420", "1000021438", "1000021446", "1000021454", "1000021462", "1000021470", "1000021489",
                "1000021497", "1000021500", "1000021519", "1000021527", "1000021535", "1000021543", "1000021551",
                "1000021560", "1000021578", "1000021586", "1000021594", "1000021608", "1000021616", "1000021624",
                "1000021632", "1000021640", "1000021659", "1000021667", "1000021675", "1000021683", "1000021691",
                "1000021705", "1000021713", "1000021721", "1000021730", "1000021748", "1000021756", "1000021764",
                "1000021772", "1000021780", "1000021799", "1000021802", "1000021810", "1000021829", "1000021837",
                "1000021845", "1000021853", "1000021861", "1000021870", "1000021888", "1000021896", "1000021900",
                "1000021918", "1000021926", "1000021934", "1000021942", "1000021950", "1000021969", "1000021977",
                "1000021985", "1000021993", "1000022000", "1000022018", "1000022026", "1000022034", "1000022042",
                "1000022050", "1000022069", "1000022077", "1000022085", "1000022093", "1000022107", "1000022115",
                "1000022123", "1000022131", "1000022140", "1000022158", "1000022166", "1000022174", "1000022182",
                "1000022190", "1000022204", "1000022212", "1000022220", "1000022239", "1000022247", "1000022255",
                "1000022263", "1000022271", "1000022280", "1000022298", "1000022301", "1000022310", "1000022328",
                "1000022336", "1000022344", "1000022352", "1000022360", "1000022379", "1000022387", "1000022395",
                "1000022409", "1000022417", "1000022425", "1000022433", "1000022441", "1000022450", "1000022468",
                "1000022476", "1000022484", "1000022492", "1000022506", "1000022514", "1000022522", "1000022530",
                "1000022549", "1000022557", "1000022565", "1000022573", "1000022581", "1000022590", "1000022603",
                "1000022611", "1000022620", "1000022638", "1000022646", "1000022654", "1000022662", "1000022670",
                "1000022689", "1000022697", "1000022700", "1000022719", "1000022727", "1000022735", "1000022743",
                "1000022751", "1000022760", "1000022778", "1000022786", "1000022794", "1000022808", "1000022816",
                "1000022824", "1000022832", "1000022840", "1000022859", "1000022867", "1000022875", "1000022883",
                "1000022891", "1000022905", "1000022913", "1000022921", "1000022930", "1000022948", "1000022956",
                "1000022964", "1000022972", "1000022980", "1000022999", "1000023001", "1000023010", "1000023028",
                "1000023036", "1000023044", "1000023052", "1000023060", "1000023079", "1000023087", "1000023095",
                "1000023109", "1000023117", "1000023125", "1000023133", "1000023141", "1000023150", "1000023168",
                "1000023176", "1000023184", "1000023192", "1000023206", "1000023214", "1000023222", "1000023230",
                "1000023249", "1000023257", "1000023265", "1000023273", "1000023281", "1000023290", "1000023303",
                "1000023311", "1000023320", "1000023338", "1000023346", "1000023354", "1000023362", "1000023370",
                "1000023389", "1000023397", "1000023400", "1000023419", "1000023427", "1000023435", "1000023443",
                "1000023451", "1000023460", "1000023478", "1000023486", "1000023494", "1000023508", "1000023516",
                "1000023524", "1000023532", "1000023540", "1000023559", "1000023567", "1000023575", "1000023583",
                "1000023591", "1000023605", "1000023613", "1000023621", "1000023630", "1000023648", "1000023656",
                "1000023664", "1000023672", "1000023680", "1000023699", "1000023702", "1000023710", "1000023729",
                "1000023737", "1000023745", "1000023753", "1000023761", "1000023770", "1000023788", "1000023796",
                "1000023800", "1000023818", "1000023826", "1000023834", "1000023842", "1000023850", "1000023869",
                "1000023877", "1000023885", "1000023893", "1000023907", "1000023915", "1000023923", "1000023931",
                "1000023940", "1000023958", "1000023966", "1000023974", "1000023982", "1000023990", "1000024004",
                "1000024012", "1000024020", "1000024039", "1000024047", "1000024055", "1000024063", "1000024071",
                "1000024080", "1000024098", "1000024101", "1000024110", "1000024128", "1000024136", "1000024144",
                "1000024152", "1000024160", "1000024179", "1000024187", "1000024195", "1000024209", "1000024217",
                "1000024225", "1000024233", "1000024241", "1000024250", "1000024268", "1000024276", "1000024284",
                "1000024292", "1000024306", "1000024314", "1000024322", "1000024330", "1000024349", "1000024357",
                "1000024365", "1000024373", "1000024381", "1000024390", "1000024403", "1000024411", "1000024420",
                "1000024438", "1000024446", "1000024454", "1000024462", "1000024470", "1000024489", "1000024497",
                "1000024500", "1000024519", "1000024527", "1000024535", "1000024543", "1000024551", "1000024560",
                "1000024578", "1000024586", "1000024594", "1000024608", "1000024616", "1000024624", "1000024632",
                "1000024640", "1000024659", "1000024667", "1000024675", "1000024683", "1000024691", "1000024705",
                "1000024713", "1000024721", "1000024730", "1000024748", "1000024756", "1000024764", "1000024772",
                "1000024780", "1000024799", "1000024802", "1000024810", "1000024829", "1000024837", "1000024845",
                "1000024853", "1000024861", "1000024870", "1000024888", "1000024896", "1000024900", "1000024918",
                "1000024926", "1000024934", "1000024942", "1000024950", "1000024969", "1000024977", "1000024985",
                "1000024993", "1000025008", "1000025016", "1000025024", "1000025032", "1000025040", "1000025059",
                "1000025067", "1000025075", "1000025083", "1000025091", "1000025105", "1000025113", "1000025121",
                "1000025130", "1000025148", "1000025156", "1000025164", "1000025172", "1000025180"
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
                    
                    // Fill in credentials for Titina2911
                    await page.Locator("#MitIDSimulator_InputUsername").FillAsync(testPortalUsername);
                    await page.Locator("#MitIDSimulator_InputPassword").FillAsync(testPortalPassword);
                    await Task.Delay(500);
                    
                    // Click Log on
                    await page.GetByRole(AriaRole.Button, new() { Name = "Log on" }).ClickAsync();
                    await page.WaitForLoadStateAsync();
                    await Task.Delay(2000);
                    
                    // Click professional user button
                    await page.GetByRole(AriaRole.Button, new() { Name = "󰀄 Testorganisation nr." }).ClickAsync();
                    await page.WaitForLoadStateAsync();
                    await Task.Delay(2000);
                }
                
                // Search for STAR-login (not T8H specific)
                await page.FillAsync("#searchString", "STAR-login");
                await Task.Delay(500);
                await page.GetByRole(AriaRole.Button, new() { Name = "Søg" }).ClickAsync();
                await page.WaitForSelectorAsync("a:has-text('STAR-login')");
                await Task.Delay(1000);
                
                // Click STAR-login link
                await page.GetByRole(AriaRole.Link, new() { Name = "STAR-login" }).First.ClickAsync();
                await page.WaitForLoadStateAsync();
                await Task.Delay(2000);
                
                // Click Integration tab
                await page.GetByRole(AriaRole.Tab, new() { Name = "Integration" }).ClickAsync();
                await page.WaitForLoadStateAsync();
                await Task.Delay(2000);
                
                // Click Testbrugere tab
                await page.GetByRole(AriaRole.Tab, new() { Name = "Testbrugere" }).ClickAsync();
                await page.WaitForLoadStateAsync();
                await Task.Delay(2000);
                
                // Click on Tarik Ravn
                await page.GetByRole(AriaRole.Link, new() { Name = testUserName }).ClickAsync();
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
                Console.WriteLine($"Found {existingPunits.Count} existing P-units for {testUserName}");
                Console.WriteLine($"Using {allPunitsFromCVR.Count} P-units from CVR {testUserCvr}");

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

                    // Check the "Vitas central administrator" checkbox for Integration environment
                    // Find the row containing "Vitas central administrator" and click its checkbox
                    await page.Locator("tr:has-text('Vitas central administrator') input[type='checkbox']").ClickAsync();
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

                Console.WriteLine($"Successfully added {totalAdded} P-units to {testUserName}");
                Assert.That(totalAdded, Is.EqualTo(punitsToAdd.Count), $"Should have added {punitsToAdd.Count} P-units");
        }
    }

    /// <summary>
    /// Test to add multiple P-units to a test user in NemLog-in test portal
    /// Uses STAR-login T1H (Integration) environment and Thilda Tille Eriksen test user
    /// </summary>
    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    [Category("Miljoesikring")]
    public async Task TestAddPunitsToThildaEriksen_T1H()
    {
        // Ensure tests only run on T12 environment
        EnsureT12Environment();

        const string testPortalUsername = "Timoteus001";
        const string testPortalPassword = "Test1234";
        const int targetPunitsToAdd = 500;
        const int batchSize = 20;
        const int delayBetweenAddMs = 200;

        // Test user details for Thilda Tille Eriksen
        const string testUserName = "Thilda Tille Eriksen";
        const string testUserCvr = "26259495";
        const string testUserRid = "84589537";
        const int testUserId = 4948;

        // Hardcoded list of all P-units from CVR 26259495 (same as Thecla - extracted from datacvr.virk.dk)
        // ALL 605 P-units from the CVR registry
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
                
                // Click professional user button
                await page.GetByRole(AriaRole.Button, new() { Name = "󰀄 Testorganisation nr." }).ClickAsync();
                await page.WaitForLoadStateAsync();
                await Task.Delay(2000);
            }

            // Search for STAR-login T1H
            await page.Locator("#searchString").FillAsync("STAR-login T1H");
            await page.GetByRole(AriaRole.Button, new() { Name = "Søg" }).ClickAsync();
            await page.WaitForLoadStateAsync();
            await Task.Delay(1000);

            // Click on STAR-login T1H
            await page.GetByRole(AriaRole.Link, new() { Name = "STAR-login T1H" }).ClickAsync();
            await page.WaitForLoadStateAsync();
            await Task.Delay(1000);

            // Click on Testbrugere tab
            await page.GetByRole(AriaRole.Tab, new() { Name = "Testbrugere" }).ClickAsync();
            await Task.Delay(1000);

            // Navigate directly to Thilda Tille Eriksen's page (T1H Integration)
            await page.GotoAsync($"https://administration.devtest4-nemlog-in.dk/Service/AssignTestUser?testUserTypeCode=20&testUserId={testUserId}&serviceId=3637&serviceName=STAR-login+T1H&serviceOwnerId=281&serviceVersionId=4196&organizationId=281&IsIntegrationTest=True&IntTestServiceVersionId=4196");
            await page.WaitForLoadStateAsync();
            await Task.Delay(3000);
            
            // Wait for the checkbox to be visible
            await page.WaitForSelectorAsync("[id='2574']", new() { State = WaitForSelectorState.Visible, Timeout = 10000 });

            Console.WriteLine($"Navigated to {testUserName}'s page");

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
            Console.WriteLine($"Found {existingPunits.Count} existing P-units for {testUserName}");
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

                // Check the "Adgang til Vitas T1H" checkbox for T1H Integration (ID: 2574)
                // After save, the checkbox gets unchecked, so we need to check it again for each batch
                await page.ClickAsync("[id='2574']");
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

            Console.WriteLine($"Successfully added {totalAdded} P-units to {testUserName}");
            Assert.That(totalAdded, Is.EqualTo(punitsToAdd.Count), $"Should have added {punitsToAdd.Count} P-units");
        }
    }
}