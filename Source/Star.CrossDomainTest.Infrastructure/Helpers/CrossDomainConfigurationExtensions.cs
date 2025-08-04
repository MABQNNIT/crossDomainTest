using Microsoft.Extensions.Configuration;
using Microsoft.Playwright;
using Star.Foundation.Framework.Configuration;
using System.Security.Cryptography.X509Certificates;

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
            if (cprs.Any())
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

            string starUiCertPath = Config.GetSection("StarUiCert").GetValue<string>("CertificateFileName") ?? throw new ApplicationException("Missing CertificateFileName");
            string starUiCertPassword = Config.GetSection("StarUiCert").GetValue<string>("CertificatePassword") ?? throw new ApplicationException("Missing CertificatePassword");
            string origin = Config.GetSection("Network").GetSection(originApplicationName).GetValue<string>("ExternalUrl") ?? throw new ApplicationException("Missing ExternalUrl for " + originApplicationName);
            
            return new ClientCertificate
            {
                PfxPath = Path.Combine(certFolder, starUiCertPath),
                Passphrase = starUiCertPassword,
                Origin = origin,
            };
        }

        public static (string Username, string Password) GetVitasCredentials()
        {
            var username = GetVitasUsername();
            var password = GetVitasPassword();
            return (username, password);
        }

        public static string GetJobAGUsername()
        {
            return Config.GetSection("JobAG").GetValue<string>("Username") ?? throw new ApplicationException("Vitas:Username not found in configuration");
        }

        public static string GetJobAGPassword()
        {
            return Config.GetSection("JobAG").GetValue<string>("Password") ?? throw new ApplicationException("Vitas:Password not found in configuration");
        }

        public static string GetVitasUsername()
        {
            return Config.GetSection("Vitas").GetValue<string>("Username") ?? throw new ApplicationException("Vitas:Username not found in configuration");
        }

        public static string GetVitasPassword()
        {
            return Config.GetSection("Vitas").GetValue<string>("Password") ?? throw new ApplicationException("Vitas:Password not found in configuration");
        }
    }
}