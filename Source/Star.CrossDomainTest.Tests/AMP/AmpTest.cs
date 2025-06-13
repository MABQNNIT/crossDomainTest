using System.Threading.Tasks;
using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.CrossDomainTest.Infrastructure.Facades.AmpPortal_ext;
using Star.CrossDomainTest.Infrastructure.Facades.AmpPortal_ext.PageObjects;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.WebApiCore.TestSuite.Attributes;

namespace Star.CrossDomainTest.Tests.AMP;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
[Category("UiTest")]
public class AmpTest : TestBase
{
    /// <summary>
    /// TEK-4319
    /// Verify that AMP Portal page loads successfully
    /// </summary>
    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    [Category("Miljoesikring")]
    public async Task VerifyAmpPortalPageLoads()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.Create();
        TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            try
            {
                // Create AMP Portal context using the new architecture
                var ampPortalContext = await executor.CreateAmpPortalContext();

                // Navigate to front page
                var frontPage = await ampPortalContext.GotoFrontPage();

                // Verify the page loaded successfully
                await frontPage.VerifyPageLoadedSuccessfully();

                // Get and verify the page title
                string pageTitle = await frontPage.GetPageTitle();
                Assert.That(string.IsNullOrEmpty(pageTitle), Is.False, "Page title should not be empty");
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