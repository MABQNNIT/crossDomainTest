using NUnit.Framework.Internal;
using Star.CrossDomainTest.Infrastructure.Attributes;
using System.Reflection;

namespace Star.CrossDomainTest.Tests
{
    [TestFixture]
    public abstract class TestBase
    {
        [TearDown]
        public async Task TearDown()
        {
            OwnerAttribute? testOwner = TestContext.CurrentContext.Test.Method?.GetCustomAttributes<OwnerAttribute>(false).SingleOrDefault();
            OwnerAttribute? testClassOwner = GetType().GetCustomAttributes<OwnerAttribute>(false).SingleOrDefault();
            TestContext.WriteLine($"Owner: {testOwner?.Team.ToString() ?? testClassOwner?.Team.ToString() ?? "Unknown"}");

            if (TestContext.CurrentContext.Result.Outcome.Status != NUnit.Framework.Interfaces.TestStatus.Passed
                && TestContext.CurrentContext.Result.Outcome.Status != NUnit.Framework.Interfaces.TestStatus.Skipped)
            {
                // Azure DevOps automatically attaches StdOut as a log file for failed tests
                await TestLogOutput.WriteToConsole(TestContext.CurrentContext.Test.FullName);
            }
        }
    }
}
