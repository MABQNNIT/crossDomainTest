using System.Reflection;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

internal static class Extensions
{
    internal static byte[] GetJobnetUiSecrets() => GetResource("Star.CrossDomainTest.Infrastructure.jobnet-ui-secrets.json");
    internal static byte[] GetLocalCertificate() => GetResource("Star.CrossDomainTest.Infrastructure.local.pfx");
    internal static byte[] GetAKasseCertificate() => GetResource("Star.CrossDomainTest.Infrastructure.MOD-TvaergaaendeTest-AKasse.pfx");
    internal static byte[] GetJobCenterCertificate() => GetResource("Star.CrossDomainTest.Infrastructure.MOD-TvaergaaendeTest-Jobcenter.pfx");
    internal static byte[] GetStarCertificate() => GetResource("Star.CrossDomainTest.Infrastructure.MOD-TvaergaaendeTest-STAR.pfx");
    internal static byte[] GetLSSClientCertificate() => GetResource("Star.CrossDomainTest.Infrastructure.Landsupport - Tx og PP.pfx");
    internal static byte[] GetRedisConfiguration() => GetResource("Star.CrossDomainTest.Infrastructure.redis.conf");
    internal static byte[] GetRedisStartupbash() => GetResource("Star.CrossDomainTest.Infrastructure.start_redis.sh");

    private static byte[] GetResource(string name)
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(name);
        if (stream is null)
        {
            throw new ApplicationException($"Unable to find resource: {name}");
        }

        using MemoryStream memoryStream = new MemoryStream();
        stream.CopyTo(memoryStream);
        return memoryStream.ToArray();
    }

    internal static string[] GetLines(this string input)
    {
        return input.Split(new string[] { "\r\n", "\n" }, StringSplitOptions.None);
    }
}