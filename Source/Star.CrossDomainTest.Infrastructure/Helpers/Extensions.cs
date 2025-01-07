using Microsoft.Playwright;
using Star.AuthAccessEngine.CodeLists;
using Star.AuthAccessEngine.CrossDomainTest;
using Star.Foundation.Framework.CodeListEnums;
using System.Reflection;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

internal static class Extensions
{
    private const string BaseResourcePath = "Star.CrossDomainTest.Infrastructure.Resources.";

    internal static byte[] GetJobnetUiSecrets() => GetResource("jobnet-ui-secrets.json");
    internal static byte[] GetLocalCertificate() => GetResource("wildcard.star.localhost_20260916.pfx");
    internal static byte[] GetAKasseCertificate() => GetResource("MOD-TvaergaaendeTest-AKasse.pfx");
    internal static byte[] GetJobCenterCertificate() => GetResource("MOD-TvaergaaendeTest-Jobcenter.pfx");
    internal static byte[] GetStarCertificate() => GetResource("MOD-TvaergaaendeTest-STAR.pfx");
    internal static byte[] GetLssClientCertificate() => GetResource("Landsupport - Tx og PP.pfx");
    internal static byte[] GetRedisConfiguration() => GetResource("redis.conf");
    internal static byte[] GetRedisStartupbash() => GetResource("start_redis.sh");

    private static byte[] GetResource(string name)
    {
        var fullPath = $"{BaseResourcePath}{name}";
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(fullPath) ??
                           throw new ApplicationException($"Unable to find resource: {fullPath}");
        using var memoryStream = new MemoryStream();
        stream.CopyTo(memoryStream);
        return memoryStream.ToArray();
    }

    internal static string[] GetLines(this string input)
    {
        return input.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
    }

    public static async Task EnsureThatTestIdExists(this IPage page, string testId)
    {
        var element = page.GetByTestId(testId);
        if (await element.CountAsync() == 0 || !await element.IsVisibleAsync())
        {
            throw new Exception($"Element with testId '{testId}' not found or not visible.");
        }
    }

    public static async Task<bool> DoesTestIdExist(this IPage page, string testId)
    {
        var element = page.GetByTestId(testId);
        return await element.CountAsync() > 0 && await element.IsVisibleAsync();
    }

    public static async Task ClickCheckBoxLabelAsync(this IPage page, ILocator checkbox)
    {
        var checkboxId = await checkbox.GetAttributeAsync("id");

        // Use the retrieved ID to locate and click the associated label
        var label = page.Locator($"label[for='{checkboxId}']");
        await label.ClickAsync();
    }

    public static ITestIdentityCreator WithAccessRoleStar(this ITestIdentityCreator creator)
    {
        foreach (StarApplication starApplication in Enum.GetValues<StarApplication>())
        {
            creator = creator.WithAccessRole(AccessRoleCodeList.STAR, OrganisationTypeCodeList.STAR, ((int)starApplication).ToString());
        }

        return creator;
    }

    public static ITestIdentityCreator WithAccessRole(this ITestIdentityCreator creator, AccessRoleCodeList accessRole, OrganisationTypeCodeList organisationType, IEnumerable<string> organisationCodes)
    {
        foreach (string organisationCode in organisationCodes)
        {
            creator = creator.WithAccessRole(accessRole, organisationType, organisationCode);
        }

        return creator;
    }
}