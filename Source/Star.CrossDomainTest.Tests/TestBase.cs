using NUnit.Framework.Interfaces;
using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.CrossDomainTest.Infrastructure.Helpers;
using System.Reflection;

namespace Star.CrossDomainTest.Tests
{
    public abstract class TestBase
    {
        [SetUp]
        public async Task FilterSetup()
        {
            await CleanupDockerNetworks();
        }

        protected virtual async Task CleanupDockerNetworks()
        {
            await DockerUtil.ClearUnusedNetworks();
        }

        [TearDown]
        public void TearDown()
        {
            TestContext context = TestContext.CurrentContext;
            if (context.Result.Outcome.Status == TestStatus.Failed)
            {
                OwnerAttribute? testOwner = context.Test.Method?.GetCustomAttributes<OwnerAttribute>(false).SingleOrDefault();
                OwnerAttribute? testClassOwner = GetType().GetCustomAttributes<OwnerAttribute>(false).SingleOrDefault();
                TestContext.WriteLine($"Owner: {testOwner?.Team.ToString() ?? testClassOwner?.Team.ToString() ?? "Unknown"}");
            }
        }
    }
}
