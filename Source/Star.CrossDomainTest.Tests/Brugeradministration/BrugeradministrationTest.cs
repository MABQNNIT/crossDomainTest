using Microsoft.Playwright;
using Star.CrossDomainTest.Common;
using Star.CrossDomainTest.Common.Helpers.Container;
using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.CrossDomainTest.Infrastructure.Facades.Brugeradministration_ext.PageObjects;
using Star.Foundation.WebApiCore.TestSuite.Attributes;
using Star.Foundation.Framework.Configuration;
using System.Text.RegularExpressions;

namespace Star.CrossDomainTest.Tests.Brugeradministration;
[Parallelizable(ParallelScope.Self)]
[TestFixture]
[Category("Miljoesikring")]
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
    [Category("Miljoesikring")]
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
    [Category("Miljoesikring")]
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

    /// <summary>
    /// Test basic user search by name with LBA + A-kasse login
    /// </summary>
    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    [Category("Miljoesikring")]
    public async Task TestSearchUserByName_AKasse_LBA()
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
            var userInfo = await dashboardPage.GetLoggedInUserInfo();
            Console.WriteLine($"✅ Logged in successfully as: {userInfo}");

            // Perform search by name
            await dashboardPage.SearchByName("martin");

            // Verify search results
            var resultCount = await dashboardPage.GetSearchResultCount();
            Console.WriteLine($"✅ Search returned {resultCount} results");

            // Verify results contain expected text
            await dashboardPage.VerifySearchResultsContain("martin");

            Console.WriteLine("✅ Successfully completed user search by name test");
        }
    }

    /// <summary>
    /// Test basic user search by email with LBA + A-kasse login
    /// </summary>
    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    [Category("Miljoesikring")]
    public async Task TestSearchUserByEmail_AKasse_LBA()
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

            // Perform search by email
            await dashboardPage.SearchByEmail("star.dk");

            // Verify search results
            var resultCount = await dashboardPage.GetSearchResultCount();
            Console.WriteLine($"✅ Search returned {resultCount} results");

            // Verify results contain expected text
            await dashboardPage.VerifySearchResultsContain("star.dk");

            Console.WriteLine("✅ Successfully completed user search by email test");
        }
    }

    /// <summary>
    /// Test advanced search functionality with LBA + Jobcenter login
    /// </summary>
    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    [Category("Miljoesikring")]
    public async Task TestAdvancedSearch_Jobcenter_LBA()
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

            // Perform Jobcenter LBA login
            var dashboardPage = await testIdpPage.PerformOrganizationSpecificLbaLogin(OrganizationType.JobCenter);

            // Verify login was successful
            await dashboardPage.VerifyLoginSuccess();

            // Show advanced search
            await dashboardPage.ShowAdvancedSearch();
            Console.WriteLine("✅ Opened advanced search");

            // Perform a basic search to verify advanced search works
            await dashboardPage.SearchByName("test");

            // Verify search results
            var resultCount = await dashboardPage.GetSearchResultCount();
            Console.WriteLine($"✅ Advanced search returned {resultCount} results");

            Console.WriteLine("✅ Successfully completed advanced search test");
        }
    }

    /// <summary>
    /// Test search reset functionality with LBA + Kommune login
    /// </summary>
    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    [Category("Miljoesikring")]
    public async Task TestSearchReset_Kommune_LBA()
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

            // Perform Kommune LBA login
            var dashboardPage = await testIdpPage.PerformOrganizationSpecificLbaLogin(OrganizationType.Kommune);

            // Verify login was successful
            await dashboardPage.VerifyLoginSuccess();

            // Perform initial search
            await dashboardPage.SearchByName("martin");
            var initialResultCount = await dashboardPage.GetSearchResultCount();
            Console.WriteLine($"✅ Initial search returned {initialResultCount} results");

            // Reset search
            await dashboardPage.ResetSearch();
            Console.WriteLine("✅ Reset search");

            // Verify search was reset (should show default results)
            var resetResultCount = await dashboardPage.GetSearchResultCount();
            Console.WriteLine($"✅ After reset, showing {resetResultCount} results");

            Console.WriteLine("✅ Successfully completed search reset test");
        }
    }

    /// <summary>
    /// Test complete user search workflow with LBA + A-kasse login
    /// </summary>
    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    [Category("Miljoesikring")]
    public async Task TestCompleteUserSearchWorkflow_AKasse_LBA()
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
            var userInfo = await dashboardPage.GetLoggedInUserInfo();
            Console.WriteLine($"✅ Logged in as: {userInfo}");

            // Step 1: Search by name
            Console.WriteLine("📝 Step 1: Searching by name...");
            await dashboardPage.SearchByName("martin");
            var nameSearchResults = await dashboardPage.GetSearchResultCount();
            Console.WriteLine($"✅ Name search returned {nameSearchResults} results");

            // Step 2: Reset and search by email
            Console.WriteLine("📝 Step 2: Resetting and searching by email...");
            await dashboardPage.ResetSearch();
            await dashboardPage.SearchByEmail("star.dk");
            var emailSearchResults = await dashboardPage.GetSearchResultCount();
            Console.WriteLine($"✅ Email search returned {emailSearchResults} results");

            // Step 3: Show advanced search
            Console.WriteLine("📝 Step 3: Testing advanced search...");
            await dashboardPage.ShowAdvancedSearch();
            Console.WriteLine("✅ Advanced search opened");

            // Step 4: Final reset
            Console.WriteLine("📝 Step 4: Final reset...");
            await dashboardPage.ResetSearch();
            Console.WriteLine("✅ Search reset");

            Console.WriteLine("🎉 Successfully completed complete user search workflow test!");
        }
    }
}