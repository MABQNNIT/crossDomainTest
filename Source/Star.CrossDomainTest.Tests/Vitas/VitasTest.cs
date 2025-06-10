using System.Threading;
using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.CrossDomainTest.Infrastructure.Facades.Vitas_ext;
using Star.CrossDomainTest.Infrastructure.Facades.Vitas_ext.PageObjects;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.WebApiCore.TestSuite.Attributes;
using Star.JobSearch.CodeLists;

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
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.Create();
        TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();
        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            VitasTestContext context = await executor.CreateVitasContext();

            try
            {
                // Step 1: Navigate to VITAS login page
                LoginPage loginPage = await context.GotoLoginPage();

                // Step 2: Login with credentials
                FrontPage frontPage = await loginPage.LoginWithCredentials();

                // Step 3: Check that "Sendte Klager" has numbers
                int sendteKlagerCount = await frontPage.GetSendteKlagerCount();
                Assert.That(sendteKlagerCount, Is.GreaterThan(0), "Sendte Klager should have a count greater than 0");

                // Step 4: Check that "Tillægsbevillinger" has numbers  
                int tillaegsbevllingerCount = await frontPage.GetTillaegsbevllingerCount();
                Assert.That(tillaegsbevllingerCount, Is.GreaterThan(0), "Tillægsbevillinger should have a count greater than 0");
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}