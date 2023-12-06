using FluentAssertions;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;

namespace Star.CrossDomainTest.Tests
{
    public class StarCertificateLoginTest
    {


        [Test]
        //INDFØR TEST HER.
        public async Task GetCertificateLoginSetup()
        {

            IContainerEnvironmentBuilder environmentBuilder = CreateStarLoginEnvironmentBuilder();

            TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

            await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
            {
                executor.Environment.StarLoginCertificateOidc.ImageVersion.Should().Be("latest-stable-2023.4");
            }
        }


        private static IContainerEnvironmentBuilder CreateStarLoginEnvironmentBuilder()
        {
            return ContainerEnvironmentBuilderFactory.Create()
                //.WithStarLoginUI()
                .WithIdentityServerDb()
                .WithIdentityServer()
                .WithIdentityServerDbSeeder()
                .WithStarLoginCertificateOidcDb()
                .WithAuthAccessDb()
                .WithAuthAccess()
                .WithTaxonomyDb()
                .WithRabbitMq()
                .WithApiGateway()
                .WithStarLoginCertificateOidc()
                .WithTaxonomyWebApi();
            //.WithTaxonomyAdmin();

        }


    }
}
