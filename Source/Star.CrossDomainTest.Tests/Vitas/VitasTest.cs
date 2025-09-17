using Star.CrossDomainTest.Common;
using Star.CrossDomainTest.Common.Helpers.Container;
using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.CrossDomainTest.Infrastructure.Facades.Vitas_ext;
using Star.CrossDomainTest.Infrastructure.Facades.Vitas_ext.PageObjects;
using Star.Foundation.WebApiCore.TestSuite.Attributes;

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
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();
        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            VitasTestContext context = await executor.CreateVitasContext();
            try
            {
                // Step 1: Navigate to VITAS login page
                LoginPage loginPage = await context.GotoLoginPage();

                // Step 2: Login with credentials
                FrontPage frontPage = await loginPage.LoginWithCredentials();

                // Step 3: Check that "Sendte Klager" returns a valid number (including 0)
                int sendteKlagerCount = await frontPage.GetSendteKlagerCount();
                Assert.That(sendteKlagerCount, Is.GreaterThanOrEqualTo(0), "Sendte Klager should return a valid number (0 or greater)");

                // Step 4: Check that "Tillægsbevillinger" returns a valid number (including 0)
                int tillaegsbevllingerCount = await frontPage.GetTillaegsbevllingerCount();
                Assert.That(tillaegsbevllingerCount, Is.GreaterThanOrEqualTo(0), "Tillægsbevillinger should return a valid number (0 or greater)");
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}