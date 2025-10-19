using Microsoft.Extensions.Configuration;
using Star.CrossDomainTest.Common.Helpers.Container;
using Star.Foundation.Framework.Configuration;

namespace Star.CrossDomainTest.Common.Helpers
{
    public static class CrossDomainConfigurationExtensions
    {
        private static readonly IConfigurationRoot Config = ConfigurationHelper.GetStarConfigurationRoot();

        public static string GetConnectionString(this DatabaseContext context, bool useDeployConnectionString = false)
        {
            return GetConnectionString(context.ConnectionName, useDeployConnectionString);
        }

        private static string GetConnectionString(string connectionName, bool useDeployConnectionString = false)
        {
            string type = useDeployConnectionString ? "DeployConnectionString" : "UserConnectionString";
            return Config.GetValue<string>($"ConnectionStrings:{connectionName}:{type}")!;
        }

        public static string GetExternalEnvironmentUrl(this string applicationName)
        {
            // Temporary hardcoded T8 URLs for Brugeradministration testing (T1 for Jobnet)
            if (applicationName == "brugeradministration")
            {
                return "https://brugeradministrationt8.starcloud.dk/";
            }
            if (applicationName == "jobnetUi")
            {
                return "https://jobnetT1.starcloud.dk/";
            }
            if (applicationName == "jobnetclassic")
            {
                return "https://jobT1.jobnettest.dk/";
            }
            if (applicationName == "lss")
            {
                return "https://landssupportT1.starcloud.dk/";
            }

            string key = $"Network__{applicationName}__ExternalUrl";
            string externalEnvironmentUrl = Config.GetSection("Network").GetSection(applicationName).GetValue<string>("ExternalUrl") ?? throw new ApplicationException(key);
            return externalEnvironmentUrl;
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