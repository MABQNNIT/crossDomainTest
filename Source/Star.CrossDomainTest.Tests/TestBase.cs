using Star.CrossDomainTest.Infrastructure.Helpers;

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
    }
}
