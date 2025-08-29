using Microsoft.Extensions.Configuration;
using Microsoft.Playwright;
using Star.Foundation.Framework.Configuration;

namespace Star.CrossDomainTest.Infrastructure
{
    internal static class Extensions
    {
        private static readonly IConfigurationRoot Config = ConfigurationHelper.GetStarConfigurationRoot();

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

        public static async Task EnsureThatTestIdExists(this IPage page, string testId)
        {
            var element = page.GetByTestId(testId);
            if (await element.CountAsync() == 0 || !await element.IsVisibleAsync())
            {
                throw new Exception($"Element with testId '{testId}' not found or not visible.");
            }
        }

        public static async Task ClickCheckBoxLabelAsync(this IPage page, ILocator checkbox)
        {
            var checkboxId = await checkbox.GetAttributeAsync("id");

            // Use the retrieved ID to locate and click the associated label
            var label = page.Locator($"label[for='{checkboxId}']");
            await label.ClickAsync();
        }

        internal static string[] GetLines(this string input)
        {
            return input.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
        }
    }
}
