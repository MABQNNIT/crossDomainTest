using System.Threading.Tasks;
using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.Foundation.WebApiCore.TestSuite.Attributes;

namespace Star.CrossDomainTest.Tests.JobAG;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
[Category("UiTest")]
public class JobAGTest : TestBase
{
    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    [Category("Miljoesikring")]
    public async Task VerifyAmpPortalPageLoads()
    {
    }
}