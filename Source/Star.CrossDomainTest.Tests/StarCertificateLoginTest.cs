using FluentAssertions;

namespace Star.CrossDomainTest.Tests
{
    public class StarCertificateLoginTest
    {


        [Test]
        [Ignore("Lav database til certificateloginoidc først...!")]
        public async Task GetCertificateLoginSetup()
        {

            IContainerEnvironmentBuilder environmentBuilder = CreateStarLoginEnvironmentBuilder();

            TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

            await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
            {
                var x = "breakpoint mig";
                executor.Environment.StarLoginCertificateOidc.ImageVersion.Should().Be("latest-stable-2024");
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
