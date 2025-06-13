using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.CrossDomainTest.Infrastructure.Facades.Lss_ext.PageObjects;
using Star.CrossDomainTest.Infrastructure.Facades.TaxonomyAdmin_ext;
using Star.CrossDomainTest.Infrastructure.Facades.TaxonomyAdmin_ext.PageObjects;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.BuilderExtensions;
using Star.Foundation.WebApiCore.TestSuite.Attributes;
using FrontPage = Star.CrossDomainTest.Infrastructure.Facades.TaxonomyAdmin_ext.PageObjects.FrontPage;
using SearchResultsPage = Star.CrossDomainTest.Infrastructure.Facades.TaxonomyAdmin_ext.PageObjects.SearchResultsPage;

namespace Star.CrossDomainTest.Tests.TaxonomyAdmin;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
[Category("UiTest")]
public class TaxonomyAdminTest : TestBase
{
    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    [Category("Miljoesikring")]
    public async Task LoginToTaxonomyAdminWithCertificateAndSearchPositions()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.Create();
        var cprs = CrossDomainConfigurationExtensions.GetTestCprNumbers();
        TestPersonBuilder builder = TestPersonBuilder.CreateFromCpr(cprs.First());

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            TaxonomyAdminTestContext context = await executor.CreateTaxonomyAdminContext();

            try
            {
                // Step 1: Navigate to TaxonomyAdmin front page (URL from configuration)
                FrontPage frontPage = await context.GotoFrontPage();

                // Step 2: Wait for positions to load
                await frontPage.WaitForPositionsToLoad();

                // Step 3: Search for "Kok" in the search field
                SearchResultsPage resultsPage = await frontPage.SearchForPosition("Kok");

                // Step 4: Verify that positions are displayed
                bool hasResults = await resultsPage.HasSearchResults();
                Assert.That(hasResults, Is.True, "Should find positions when searching for 'Kok'");

                // Step 5: Verify specific elements are visible
                int positionCount = await resultsPage.GetPositionCount();
                Assert.That(positionCount, Is.GreaterThan(0), "Should display at least one position in search results");

                // Optional: Verify that "Kok" is actually in the results
                bool containsKok = await resultsPage.ContainsPosition("Kok");
                Assert.That(containsKok, Is.True, "Search results should contain 'Kok' position");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Test failed with exception: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                throw;
            }
        }
    }
}