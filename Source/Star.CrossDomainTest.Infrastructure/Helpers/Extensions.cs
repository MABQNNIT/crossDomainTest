using System.Reflection;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

internal static class Extensions
{
    private const string BaseResourcePath = "Star.CrossDomainTest.Infrastructure.Resources.";

    internal static byte[] GetJobnetUiSecrets() => GetResource("jobnet-ui-secrets.json");
    internal static byte[] GetLocalCertificate() => GetResource("local.pfx");
    internal static byte[] GetAKasseCertificate() => GetResource("MOD-TvaergaaendeTest-AKasse.pfx");
    internal static byte[] GetJobCenterCertificate() => GetResource("MOD-TvaergaaendeTest-Jobcenter.pfx");
    internal static byte[] GetStarCertificate() => GetResource("MOD-TvaergaaendeTest-STAR.pfx");
    internal static byte[] GetLssClientCertificate() => GetResource("Landsupport - Tx og PP.pfx");
    internal static byte[] GetRedisConfiguration() => GetResource("Star.CrossDomainTest.Infrastructure.redis.conf");
    internal static byte[] GetRedisStartupbash() => GetResource("Star.CrossDomainTest.Infrastructure.start_redis.sh");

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
}