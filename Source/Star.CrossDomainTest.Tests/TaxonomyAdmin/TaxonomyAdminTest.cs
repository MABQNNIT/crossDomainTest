using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.CrossDomainTest.Infrastructure.Facades.TaxonomyAdmin_ext;
using Star.CrossDomainTest.Infrastructure.Facades.TaxonomyAdmin_ext.PageObjects;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.WebApiCore.TestSuite.Attributes;

namespace Star.CrossDomainTest.Tests.TaxonomyAdmin;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
[Category("UiTest")]
public class TaxonomyAdminTest : TestBase
{
    [Test,Owner(Team.Plan)] 
    [JiraIssue("TODO")]
    [Category("Miljoesikring")]
    public async Task LoginToTaxonomyAdminWithCertificateAndSearchPositions()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.Create();
        var cprs = CrossDomainConfigurationExtensions.GetTestCprNumbers();
        ITestPersonBuilder builder = TestPersonBuilder.CreateFromCpr(cprs.First());

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            TaxonomyAdminTestContext context = await executor.CreateTaxonomyAdminContext();

            try
            {
                FrontPage frontPage = await context.GotoFrontPage();
                await Console.Out.WriteLineAsync("Successfully navigated to front page.");

                // Step 2: Wait for positions to load
                await frontPage.WaitForPositionsToLoad();
                await Console.Out.WriteLineAsync("Positions loaded successfully.");

                // Step 3: Search for "Kok"
                SearchResultsPage resultsPage = await frontPage.SearchForPosition("Kok");
                await Console.Out.WriteLineAsync("Search for 'Kok' completed.");

                // Step 4: Verify that positions are displayed
                bool hasResults = await resultsPage.HasSearchResults();
                Assert.That(hasResults, Is.True, "Should find positions when searching for 'Kok'");

                // Step 5: Verify specific elements are visible
                int positionCount = await resultsPage.GetPositionCount();
                Assert.That(positionCount, Is.GreaterThan(0), "Should display at least one position in search results");

                // Step 6: Verify that "Kok" is in the results
                bool containsKok = await resultsPage.ContainsPosition("Kok");
                Assert.That(containsKok, Is.True, "Search results should contain 'Kok' position");

                // Step 7: Close the page
                await frontPage.ClosePage();
                await Console.Out.WriteLineAsync("Test completed successfully.");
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