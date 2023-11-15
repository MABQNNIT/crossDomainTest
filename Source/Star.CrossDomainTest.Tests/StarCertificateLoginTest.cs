using Microsoft.Data.SqlClient;
using Star.Taxonomy.Esco.Services.ClientApi.Shared;
using UpdateOccupationDto = Star.Taxonomy.Esco.Services.ClientApi.V2.EscoStar.UpdateOccupationDto;
using UpdateOccupationRequestDto = Star.Taxonomy.Esco.Services.ClientApi.V2.EscoStar.UpdateOccupationRequestDto;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Microsoft.Playwright.NUnit;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.LogValidation.Ecs;
namespace Star.CrossDomainTest.Tests
{
    public class StarCertificateLoginTest
    {


        [Test]
        [Ignore("Lav database til certificateloginoidc først...!")]
        public async Task TaxonomyJobCenterGetOccupations()
        {

            IContainerEnvironmentBuilder environmentBuilder = CreateStarLoginEnvironmentBuilder();

            TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

            await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
            {
                var x = "breakpoint mig";
            }


        }


        private static IContainerEnvironmentBuilder CreateStarLoginEnvironmentBuilder()
        {
            return ContainerEnvironmentBuilderFactory.Create()
                .WithStarLoginUI()
                .WithIdentityServerDb()
                .WithIdentityServer()
                .WithIdentityServerDbSeeder()
                .WithStarLoginCertificateOidcDb()
                .WithStarLoginCertificateOidc()
                .WithAuthAccessDb()
                .WithAuthAccess()
                .WithTaxonomyDb()
                .WithRabbitMq()
                .WithApiGateway()
                .WithTaxonomyWebApi()
                .WithTaxonomyAdmin();

        }


    }
}
