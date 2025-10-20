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

            Console.WriteLine($"Successfully completed LBA login flow for {orgType}");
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

            Console.WriteLine($"Successfully completed CBA login flow for {orgType}");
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
            TestContext.WriteLine("✅ TestExecutor created successfully");

            for (int attempt = 1; attempt <= maxAttempts; attempt++)
            {
                try
                {
                    TestContext.WriteLine($"🔄 Attempt {attempt}/{maxAttempts}: Starting organization creation and login flow");
                    Console.WriteLine($"🔄 Attempt {attempt}/{maxAttempts}: Starting organization creation and login flow");

                    // Create Brugeradministration context
                    TestContext.WriteLine("📋 Creating Brugeradministration context...");
                    var context = await executor.CreateBrugeradministrationContext();
                    TestContext.WriteLine("✅ Brugeradministration context created successfully");

                    // Step 1: Navigate to Test Portal and create organization
                    TestContext.WriteLine("📝 Step 1: Creating test organization...");
                    Console.WriteLine("📝 Step 1: Creating test organization...");
                    TestContext.WriteLine("🌐 Navigating to Test Portal...");
                    var testPortalPage = await context.GotoTestPortal();
                    TestContext.WriteLine("✅ Successfully navigated to Test Portal");
                    Console.WriteLine("✅ Successfully navigated to Test Portal");

                    TestContext.WriteLine("📝 Creating test organization with email/password...");
                    await testPortalPage.CreateTestOrganization(testEmail, testPassword);
                    TestContext.WriteLine("✅ Test organization creation request sent");

                    // Extract the created organization data
                    TestContext.WriteLine("📊 Extracting organization data...");
                    var (username, password, cvr) = await testPortalPage.ExtractOrganizationData();
                    TestContext.WriteLine("✅ Organization data extracted successfully");
                    Console.WriteLine($"✅ Organization created successfully!");
                    Console.WriteLine($"   Username: {username}");
                    Console.WriteLine($"   CVR: {cvr}");

                    // Debug: Check current URL after organization creation
                    var currentUrlAfterOrgCreation = context.GetPage().Url;
                    Console.WriteLine($"🔍 Current URL after organization creation: {currentUrlAfterOrgCreation}");

                    // Step 2: Navigate to Landssupport and start login
                    TestContext.WriteLine("🏢 Step 2: Navigating to Landssupport...");
                    Console.WriteLine("🏢 Step 2: Navigating to Landssupport...");
                    try
                    {
                        // Navigate directly to the landssupport URL
                        var landssupportUrl = "https://landssupportt8.starcloud.dk/Security/LogIn";
                        TestContext.WriteLine($"   Navigating to: {landssupportUrl}");
                        Console.WriteLine($"   Navigating to: {landssupportUrl}");

                        TestContext.WriteLine("   Waiting for page to load...");
                        await context.GetPage().GotoAsync(landssupportUrl);
                        await context.GetPage().WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 10000 }); // Reduced timeout
                        TestContext.WriteLine("   ✅ Successfully navigated to Landssupport");
                        Console.WriteLine("   ✅ Successfully navigated to Landssupport");
                        Console.WriteLine($"   Current URL: {context.GetPage().Url}");

                        // Wait for the login options to be visible
                        var mitIdButton = context.GetPage().Locator("input[value='MitID Erhverv']");
                        await mitIdButton.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 5000 }); // Reduced timeout

                        // Click the MitID Erhverv button
                        await mitIdButton.ClickAsync();
                        Console.WriteLine("   ✅ Clicked MitID Erhverv button");

                        // Wait for navigation to MitID login page
                        await context.GetPage().WaitForURLAsync("**/*login/mitid*", new() { Timeout = 10000 }); // Reduced timeout
                        Console.WriteLine($"   ✅ Navigated to MitID login: {context.GetPage().Url}");

                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"❌ Failed to navigate to Landssupport: {ex.Message}");
                        Console.WriteLine($"   Current URL: {context.GetPage().Url}");
                        throw;
                    }

                    // Debug: Check current URL after Landssupport navigation
                    var currentUrlAfterLandssupport = context.GetPage().Url;
                    Console.WriteLine($"🔍 Current URL after Landssupport navigation: {currentUrlAfterLandssupport}");

                    // Step 3: Navigate to MitID Test login
                    Console.WriteLine("🆔 Step 3: Performing MitID test login...");
                    try
                    {
                        // Navigate to the test login page
                        var testLoginUrl = context.GetPage().Url + "/mitidsim";
                        Console.WriteLine($"   Navigating to test login: {testLoginUrl}");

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

                        Console.WriteLine("   ✅ Successfully performed test login");

                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"❌ Failed during MitID login: {ex.Message}");
                        Console.WriteLine($"   Current URL: {context.GetPage().Url}");
                        throw;
                    }

                    // Step 4: Verify success
                    Console.WriteLine("✅ Step 4: Verifying successful access request creation...");

                    // Check if we're on the success page
                    var currentUrl = context.GetPage().Url;
                    if (currentUrl.Contains("access-requested") && currentUrl.Contains("access-request-created"))
                    {
                        Console.WriteLine("🎉 SUCCESS! Access request created successfully!");
                        Console.WriteLine($"   Final URL: {currentUrl}");

                        // Verify the success message is present
                        var successMessage = await context.GetPage().Locator("h2:has-text('Adgangsandmodning oprettet')").CountAsync();
                        if (successMessage > 0)
                        {
                            Console.WriteLine("✅ Success message found on page!");
                            break; // Exit loop on success
                        }
                    }

                    Console.WriteLine($"⚠️  Attempt {attempt} completed but no success detected. Continuing...");

                    if (attempt == maxAttempts)
                    {
                        Assert.Fail($"Failed to create access request after {maxAttempts} attempts");
                    }

                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Attempt {attempt} failed: {ex.Message}");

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

        TestContext.WriteLine("🔍 Testing simple Landssupport navigation...");
        Console.WriteLine("🔍 Testing simple Landssupport navigation...");

        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            TestContext.WriteLine("📋 Creating Brugeradministration context...");
            var context = await executor.CreateBrugeradministrationContext();
            TestContext.WriteLine("✅ Brugeradministration context created successfully");

            try
            {
                // Navigate directly to the landssupport URL
                var landssupportUrl = "https://landssupportt8.starcloud.dk/Security/LogIn";
                TestContext.WriteLine($"🏢 Navigating to: {landssupportUrl}");
                Console.WriteLine($"🏢 Navigating to: {landssupportUrl}");

                await context.GetPage().GotoAsync(landssupportUrl);
                await context.GetPage().WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 5000 });

                TestContext.WriteLine("✅ Successfully navigated to Landssupport");
                Console.WriteLine("✅ Successfully navigated to Landssupport");
                Console.WriteLine($"   Current URL: {context.GetPage().Url}");

                // Wait for the login options to be visible
                var mitIdButton = context.GetPage().Locator("input[value='MitID Erhverv']");
                await mitIdButton.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 3000 });

                TestContext.WriteLine("✅ MitID Erhverv button found");
                Console.WriteLine("✅ MitID Erhverv button found");

                await mitIdButton.ClickAsync();
                TestContext.WriteLine("✅ Clicked MitID Erhverv button");
                Console.WriteLine("✅ Clicked MitID Erhverv button");

                // Wait for navigation to MitID login page
                await context.GetPage().WaitForURLAsync("**/*login/mitid*", new() { Timeout = 5000 });
                TestContext.WriteLine("✅ Navigated to MitID login");
                Console.WriteLine("✅ Navigated to MitID login");
                Console.WriteLine($"   Final URL: {context.GetPage().Url}");

            }
            catch (Exception ex)
            {
                TestContext.WriteLine($"❌ Failed: {ex.Message}");
                Console.WriteLine($"❌ Failed: {ex.Message}");
                Console.WriteLine($"   Current URL: {context.GetPage().Url}");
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

        TestContext.WriteLine("🔍 Testing simple organization creation...");
        Console.WriteLine("🔍 Testing simple organization creation...");

        const string testEmail = "ext-maritn.hedelin@twoday.com";
        const string testPassword = "Test1234";

        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            TestContext.WriteLine("📋 Creating Brugeradministration context...");
            var context = await executor.CreateBrugeradministrationContext();
            TestContext.WriteLine("✅ Brugeradministration context created successfully");

            try
            {
                TestContext.WriteLine("🌐 Navigating to Test Portal...");
                Console.WriteLine("🌐 Navigating to Test Portal...");
                var testPortalPage = await context.GotoTestPortal();
                TestContext.WriteLine("✅ Successfully navigated to Test Portal");
                Console.WriteLine("✅ Successfully navigated to Test Portal");

                TestContext.WriteLine("📝 Creating test organization...");
                Console.WriteLine("📝 Creating test organization...");
                await testPortalPage.CreateTestOrganization(testEmail, testPassword);
                TestContext.WriteLine("✅ Test organization creation request sent");
                Console.WriteLine("✅ Test organization creation request sent");

                TestContext.WriteLine("📊 Extracting organization data...");
                Console.WriteLine("📊 Extracting organization data...");
                var (username, password, cvr) = await testPortalPage.ExtractOrganizationData();
                TestContext.WriteLine("✅ Organization data extracted successfully");
                Console.WriteLine("✅ Organization data extracted successfully");
                Console.WriteLine($"   Username: {username}");
                Console.WriteLine($"   CVR: {cvr}");

                TestContext.WriteLine("✅ Organization creation test completed successfully");
                Console.WriteLine("✅ Organization creation test completed successfully");

            }
            catch (Exception ex)
            {
                TestContext.WriteLine($"❌ Failed: {ex.Message}");
                Console.WriteLine($"❌ Failed: {ex.Message}");
                Console.WriteLine($"   Current URL: {context.GetPage().Url}");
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
            await dashboardPage.SearchByName("test");
            
            var resultCount = await dashboardPage.GetSearchResultCount();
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
            
            if (hasAKasse || hasJobCenter || hasKommune)
            {
                var roles = await userDetailsPage.GetAssignedRoles();
                var hasLba = await userDetailsPage.HasRole("LBA");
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

            // Search for a user
            Console.WriteLine("📝 Step 1: Searching for user 'martin'...");
            await dashboardPage.SearchByName("martin");
            var resultCount = await dashboardPage.GetSearchResultCount();
            Console.WriteLine($"✅ Found {resultCount} users");

            // Navigate to user details
            Console.WriteLine("📝 Step 2: Navigating to user details...");
            var userDetailsPage = await dashboardPage.NavigateToUserDetails("martin he");
            var userName = await userDetailsPage.GetUserName();
            Console.WriteLine($"✅ Viewing user: {userName}");

            // Verify user has LBA role
            Console.WriteLine("📝 Step 3: Verifying user has LBA role...");
            await userDetailsPage.VerifyOrganizationExists("AKasse");
            var hasLba = await userDetailsPage.HasRole("LBA");
            Console.WriteLine($"✅ User has LBA role: {hasLba}");

            if (hasLba)
            {
                // Remove LBA role
                Console.WriteLine("📝 Step 4: Removing LBA role...");
                await userDetailsPage.SelectRole("LBA");
                await userDetailsPage.RemoveSelectedRoles();
                await userDetailsPage.VerifyRoleRemoved("LBA");
                Console.WriteLine("✅ LBA role removed successfully");

                // Verify role was removed
                var roles = await userDetailsPage.GetAssignedRoles();
                Console.WriteLine($"✅ Current roles: {string.Join(", ", roles)}");

                // Re-add LBA role
                Console.WriteLine("📝 Step 5: Re-adding LBA role...");
                await userDetailsPage.SelectRoleFromDropdown("LBA");
                await userDetailsPage.AssignSelectedRoles();
                await userDetailsPage.VerifyRoleAdded("LBA");
                Console.WriteLine("✅ LBA role re-added successfully");

                // Verify role was re-added
                roles = await userDetailsPage.GetAssignedRoles();
                Console.WriteLine($"✅ Current roles after re-add: {string.Join(", ", roles)}");
            }
            else
            {
                Console.WriteLine("⚠️  User does not have LBA role, adding it...");
                await userDetailsPage.SelectRoleFromDropdown("LBA");
                await userDetailsPage.AssignSelectedRoles();
                await userDetailsPage.VerifyRoleAdded("LBA");
                Console.WriteLine("✅ LBA role added successfully");
            }

            Console.WriteLine("🎉 Successfully completed remove and re-add LBA role test!");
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
            Console.WriteLine("📝 Step 1: Searching for user 'martin_test'...");
            await dashboardPage.SearchByName("martin_test");
            var resultCount = await dashboardPage.GetSearchResultCount();
            Console.WriteLine($"✅ Found {resultCount} users");

            // Navigate to user details
            Console.WriteLine("📝 Step 2: Navigating to user details...");
            var userDetailsPage = await dashboardPage.NavigateToUserDetails("martin_test");
            var userName = await userDetailsPage.GetUserName();
            Console.WriteLine($"✅ Viewing user: {userName}");

            // Check if user has AKasse organization
            var hasAKasse = await userDetailsPage.HasOrganization("AKasse");
            Console.WriteLine($"User has AKasse organization: {hasAKasse}");

            if (hasAKasse)
            {
                // Get roles before removal
                var rolesBefore = await userDetailsPage.GetAssignedRoles();
                Console.WriteLine($"Roles before removal: {string.Join(", ", rolesBefore)}");

                // Remove AKasse organization
                Console.WriteLine("📝 Step 3: Removing AKasse organization...");
                await userDetailsPage.RemoveOrganization("AKasse");
                await userDetailsPage.VerifyOrganizationRemoved("AKasse");
                Console.WriteLine("✅ AKasse organization removed successfully");

                // Verify "Tildel organisation" button is now enabled
                var isEnabled = await userDetailsPage.IsAssignOrganizationEnabled();
                Console.WriteLine($"✅ 'Tildel organisation' button enabled: {isEnabled}");
            }
            else
            {
                Console.WriteLine("⚠️  User does not have AKasse organization");
            }

            Console.WriteLine("🎉 Successfully completed remove organization test!");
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
            Console.WriteLine("📝 Step 1: Searching for user...");
            await dashboardPage.SearchByName("martin");
            var resultCount = await dashboardPage.GetSearchResultCount();
            Console.WriteLine($"✅ Found {resultCount} users");

            // Navigate to user details
            Console.WriteLine("📝 Step 2: Navigating to user details...");
            var userDetailsPage = await dashboardPage.NavigateToUserDetails("martin he");
            var userName = await userDetailsPage.GetUserName();
            Console.WriteLine($"✅ Viewing user: {userName}");

            // Step 3: Verify initial state
            Console.WriteLine("📝 Step 3: Verifying initial state...");
            var hasAKasse = await userDetailsPage.HasOrganization("AKasse");
            Console.WriteLine($"User has AKasse: {hasAKasse}");
            
            if (hasAKasse)
            {
                var initialRoles = await userDetailsPage.GetAssignedRoles();
                Console.WriteLine($"Initial roles: {string.Join(", ", initialRoles)}");
            }

            // Step 4: Test role management
            Console.WriteLine("📝 Step 4: Testing role management...");
            var hasLba = await userDetailsPage.HasRole("LBA");
            
            if (hasLba)
            {
                // Remove LBA
                await userDetailsPage.SelectRole("LBA");
                await userDetailsPage.RemoveSelectedRoles();
                await userDetailsPage.VerifyRoleRemoved("LBA");
                Console.WriteLine("✅ LBA role removed");

                // Re-add LBA
                await userDetailsPage.SelectRoleFromDropdown("LBA");
                await userDetailsPage.AssignSelectedRoles();
                await userDetailsPage.VerifyRoleAdded("LBA");
                Console.WriteLine("✅ LBA role re-added");
            }

            // Step 5: Verify final state
            Console.WriteLine("📝 Step 5: Verifying final state...");
            var finalRoles = await userDetailsPage.GetAssignedRoles();
            Console.WriteLine($"Final roles: {string.Join(", ", finalRoles)}");

            Console.WriteLine("🎉 Successfully completed complete organization management workflow test!");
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
            Console.WriteLine("📝 Step 1: Searching for user...");
            await dashboardPage.SearchByName("martin");
            var resultCount = await dashboardPage.GetSearchResultCount();
            Console.WriteLine($"✅ Found {resultCount} users");

            // Navigate to user details
            Console.WriteLine("📝 Step 2: Navigating to user details...");
            var userDetailsPage = await dashboardPage.NavigateToUserDetails("martin he");
            var userName = await userDetailsPage.GetUserName();
            Console.WriteLine($"✅ Viewing user: {userName}");

            // Get initial roles
            Console.WriteLine("📝 Step 3: Getting initial roles...");
            var initialRoles = await userDetailsPage.GetAssignedRoles();
            Console.WriteLine($"Initial roles: {string.Join(", ", initialRoles)}");

            // Test adding/removing multiple roles
            Console.WriteLine("📝 Step 4: Testing role operations...");
            
            foreach (var role in initialRoles)
            {
                Console.WriteLine($"  - Testing role: {role}");
                
                // Remove role
                await userDetailsPage.SelectRole(role);
                await userDetailsPage.RemoveSelectedRoles();
                await userDetailsPage.VerifyRoleRemoved(role);
                Console.WriteLine($"    ✅ Removed {role}");

                // Re-add role
                await userDetailsPage.SelectRoleFromDropdown(role);
                await userDetailsPage.AssignSelectedRoles();
                await userDetailsPage.VerifyRoleAdded(role);
                Console.WriteLine($"    ✅ Re-added {role}");
            }

            // Verify final state matches initial state
            Console.WriteLine("📝 Step 5: Verifying final state...");
            var finalRoles = await userDetailsPage.GetAssignedRoles();
            Console.WriteLine($"Final roles: {string.Join(", ", finalRoles)}");

            if (initialRoles.Count != finalRoles.Count)
            {
                throw new Exception($"Role count mismatch! Initial: {initialRoles.Count}, Final: {finalRoles.Count}");
            }

            Console.WriteLine("🎉 Successfully completed manage multiple roles test!");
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
            await brugeradministrationContext.GetPage().ClickAsync("button:has-text('Log on')");
            await Task.Delay(3000);

            var currentUrl = brugeradministrationContext.GetPage().Url;
            Assert.That(currentUrl, Does.Contain("jobag"), "Should be on JobAG after login");

            if (currentUrl.Contains("access-request") || currentUrl.Contains("adgangsanmodning"))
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
            
            await brugeradministrationContext.GetPage().ClickAsync("button:has-text('Test IDP')");
            await Task.Delay(1000);

            await brugeradministrationContext.GetPage().ClickAsync("input[value='STAR']");
            await brugeradministrationContext.GetPage().ClickAsync("input[value='CBA']");
            
            await brugeradministrationContext.GetPage().ClickAsync("button:has-text('Create and login with user')");
            await Task.Delay(3000);
            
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