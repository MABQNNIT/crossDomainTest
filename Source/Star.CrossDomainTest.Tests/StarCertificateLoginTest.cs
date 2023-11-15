using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Tests
{
    public class StarCertificateLoginTest
    {

        private static IContainerEnvironmentBuilder CreateStarLoginEnvironmentBuilder()
        {
            return ContainerEnvironmentBuilderFactory.Create()
                .WithTaxonomyAdmin()
                .WithTaxonomyWebApi()
                .WithTaxonomyDb()
                .WithIdentityServer()
                .WithIdentityServerDbSeeder()
                .WithIdentityServerDb()
                .WithStarLoginUI()
                .WithStarLoginCertificateOidc()
                .WithStarLoginCertificateOidcDb()
                .WithAuthAccess()
                .WithAuthAccessDb()
                .WithApiGateway();

        }


    }
}
