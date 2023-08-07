using System;
using System.IO;
using System.Reflection;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

internal static class Extensions
{
    internal static byte[] GetLocalCertificate() => GetResource("Star.CrossDomainTest.Infrastructure.local.pfx");
    internal static byte[] GetClientCertificate() => GetResource("Star.CrossDomainTest.Infrastructure.Modernisering funktionscertifikat.pfx");
    internal static byte[] GetLSSClientCertificate() => GetResource("Star.CrossDomainTest.Infrastructure.Landsupport - Tx og PP.pfx");

    private static byte[] GetResource(string name)
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(name);
        using MemoryStream memoryStream = new MemoryStream();
        stream.CopyTo(memoryStream);
        return memoryStream.ToArray();
    }

    internal static string[] GetLines(this string input)
    {
        return input.Split(new string[] { "\r\n", "\n" }, StringSplitOptions.None);
    }
}