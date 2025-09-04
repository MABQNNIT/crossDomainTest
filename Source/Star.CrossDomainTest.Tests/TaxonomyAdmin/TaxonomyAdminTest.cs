using Star.CrossDomainTest.Common;
using Star.CrossDomainTest.Common.Helpers;
using Star.CrossDomainTest.Common.Helpers.Container;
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
    [Test, Owner(Team.Plan)] 
    [JiraIssue("TODO")]
    [Category("Miljoesikring")]
    public async Task LoginToTaxonomyAdminWithCertificateAndSearchPositions()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        var cprs = CrossDomainConfigurationExtensions.GetTestCprNumbers();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.CreateFromCpr(cprs.First());

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            TaxonomyAdminTestContext context = await executor.CreateTaxonomyAdminContext();

            try
            {
                // Step 1: Navigate to TaxonomyAdmin front page
                FrontPage frontPage = await context.GotoFrontPage();

                // Step 2: Wait for positions to load
                await frontPage.WaitForPositionsToLoad();

                // Step 3: Search for "Kok"
                SearchResultsPage resultsPage = await frontPage.SearchForPosition("Kok");

                // Step 4: Verify that stillinger are displayed
                bool hasResults = await resultsPage.HasSearchResults();
                Assert.That(hasResults, Is.True, "Should find positions when searching for 'Kok'");

                // Step 5: Close the page
                await frontPage.ClosePage();
            }
            catch (Exception ex)
            {
                throw new Exception($"Exception: {ex.Message}");
            }
        }
    }
}