using System.Reflection;
using System.Runtime.InteropServices;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

internal static class Extensions
{
    internal static byte[] GetJobnetUiSecrets() => GetResource("Star.CrossDomainTest.Infrastructure.jobnet-ui-secrets.json");
    internal static byte[] GetLocalCertificate() => GetResource("Star.CrossDomainTest.Infrastructure.local.pfx");
    internal static byte[] GetClientCertificate() => GetResource("Star.CrossDomainTest.Infrastructure.Modernisering funktionscertifikat.pfx");
    internal static byte[] GetLSSClientCertificate() => GetResource("Star.CrossDomainTest.Infrastructure.Landsupport - Tx og PP.pfx");
    internal static string GetTraefikConfig() => GetFolderPath("traefik_config");
    internal static string GetTraefikSSLConfig() => GetFolderPath("ssl_config/ca");
    internal static string GetTraefikCerts() => GetFolderPath("traefik_config/certs");
    internal static string GetDockerSocketPath()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            // Docker on Windows typically uses a named pipe
            return "npipe://./pipe/docker_engine";
        }
        else
        {
            // Docker on Linux and macOS uses a Unix socket
            return "/var/run/docker.sock";
        }
    }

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
    private static string GetFolderPath(string folderName)
    {
        // Get the absolute path of the executing assembly
        var assemblyLocation = Assembly.GetExecutingAssembly().Location;
        var assemblyDirectory = Path.GetDirectoryName(assemblyLocation);

        // Combine the assembly directory with the relative path to your folder
        var folderPath = Path.Combine(assemblyDirectory, "..", "..", "..", "..", "Star.CrossDomainTest.Infrastructure", "VolumeContents", folderName);

        // Check if the directory exists
        if (!Directory.Exists(folderPath))
        {
            throw new ApplicationException($"Unable to find folder: {folderPath}");
        }

        return folderPath;
    }

    internal static string[] GetLines(this string input)
    {
        return input.Split(new string[] { "\r\n", "\n" }, StringSplitOptions.None);
    }
}