using Microsoft.Extensions.Configuration;
using Microsoft.Playwright;
using Star.Foundation.Framework.Configuration;

namespace Star.CrossDomainTest.Infrastructure.Helpers
{
    public static class CrossDomainConfigurationExtensions
    {
        private static readonly IConfigurationRoot Config = ConfigurationHelper.GetStarConfigurationRoot();

        public static string GetConnectionString(this DatabaseContext context, bool useDeployConnectionString = false)
        {
            string type = useDeployConnectionString ? "DeployConnectionString" : "UserConnectionString";
            return Config.GetValue<string>($"ConnectionStrings:{context.ConnectionName}:{type}")!;
        }

        public static string GetExternalEnvironmentUrl(this string applicationName)
        {
            string key = $"Network__{applicationName}__ExternalUrl";
            string externalEnvironmentUrl = Config.GetSection("Network").GetSection(applicationName).GetValue<string>("ExternalUrl") ?? throw new ApplicationException(key);
            return externalEnvironmentUrl;
        }

        public static IEnumerable<string> GetTestCprNumbers()
        {
            var cprs = Config.GetValue<string>("TestUsersCprNumbers")!.Split(',');
            if(cprs.Any())
            {
                return cprs;
            }
            throw new ApplicationException("TestUsersCprNumbers");
        }

        public static ClientCertificate GetStarUiCertificate(string originApplicationName)
        {
            string certFolder = Path.GetFullPath(
                Path.Combine(AppContext.BaseDirectory,
                    @"..\..\..\..\Star.CrossDomainTest.Infrastructure\Resources\"));

            string starUiCertPath = Config.GetSection("StarUiCert").GetValue<string>("CertificateFileName") ?? throw new ApplicationException("CertificateFileName");
            string starUiCertPassword = Config.GetSection("StarUiCert").GetValue<string>("CertificatePassword") ?? throw new ApplicationException("CertificatePassword");
            string origin = Config.GetSection("Network").GetSection(originApplicationName).GetValue<string>("ExternalUrl") ?? throw new ApplicationException("ExternalUrl for " + originApplicationName );
            return new ClientCertificate
            {
                PfxPath = Path.Combine(certFolder, starUiCertPath),
                Passphrase = starUiCertPassword,
                Origin = origin
            };
        }
    }
}