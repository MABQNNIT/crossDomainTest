using System.Text;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;

namespace Star.CrossDomainTest.Infrastructure.Helpers.EventMonitor;

internal static class LogReader
{
    //private const string LogDirectory = @"C:\Users\ThomasSøbyIngwersen\.starlight-kit\starlogs";
    private const string LogDirectory = "starlogs";

    public static async IAsyncEnumerable<LogOutput> GetLogs(IActiveEnvironments activeEnvironments)
    {
        var root = new DirectoryInfo(LogDirectory);
        foreach (DirectoryInfo containerLogDirectory in root.GetDirectories())
        {
            if (IsActiveEnvironmentLog(containerLogDirectory, activeEnvironments))
            {
                yield return await ReadLogs(containerLogDirectory);
            }
        }
    }

    private static bool IsActiveEnvironmentLog(DirectoryInfo containerLogDirectory, IActiveEnvironments activeEnvironments)
    {
        Dictionary<string, bool> map = new Dictionary<string, bool>()
        {
            { "borgerkommunikation", activeEnvironments.HasBorgerkommunikation },
            { "borgerindsats", activeEnvironments.HasBorgerindsats },
            { "eksternkommunikation", activeEnvironments.HasEksternKommunikation },
            { "jobsearch", activeEnvironments.HasJobSearch},
            { "komposit", activeEnvironments.HasKomposit },
            { "kontaktforloeb", activeEnvironments.HasKontaktforloeb },
            { "match", activeEnvironments.HasMatch },
            { "taxonomy", activeEnvironments.HasTaxonomy },
            { "virksomhedsindsats", activeEnvironments.HasVirksomhedsIndsats},
            { "visiteringogstatus", activeEnvironments.HasVisiteringOgStatus},
            { "ydelsesudstilling", activeEnvironments.HasYdelsesudstilling}
        };

        var environment = containerLogDirectory.Name.Split('-')[0];

        if (map.ContainsKey(environment) && !map[environment])
        {
            return false;
        }

        return true;
    }

    public static async Task<LogOutput> GetLogs(string containerName)
    {
        var root = new DirectoryInfo(LogDirectory);
        var containerLogDirectory = root.GetDirectories().SingleOrDefault(x => x.Name == containerName) ?? throw new InvalidOperationException($"Logs for container {containerName} not found");

        return await ReadLogs(containerLogDirectory);
    }

    private static async Task<LogOutput> ReadLogs(DirectoryInfo containerLogDirectory)
    {
        string containerName = containerLogDirectory.Name;

        StringBuilder builder = new StringBuilder();
        foreach (FileInfo logFile in containerLogDirectory.GetFiles())
        {
            using (var stream = logFile.Open(FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (var reader = new StreamReader(stream))
            {
                builder.AppendLine(await reader.ReadToEndAsync());
            }
        }
        return new LogOutput(containerName, builder.ToString());
    }
}

