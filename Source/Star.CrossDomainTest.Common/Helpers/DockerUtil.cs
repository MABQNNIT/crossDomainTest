using System.Diagnostics;
using System.Text.RegularExpressions;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

public static class DockerUtil
{
    public static Task<string> GetImageShaAsync(string containerName)
    {
        string arguments = $"inspect --format='{{{{.Image}}}}' {containerName}";

        return ExecDockerCommandAsync(arguments);
    }

    public static async Task<ICollection<int>> GetExposedPortNumbersAsync()
    {
        string arguments = "ps --format \"{{.Ports}}\"";

        List<int> ports = new ();
        string result = await ExecDockerCommandAsync(arguments);
        Regex portRegex = new Regex(@"0.0.0.0:(\d+)->");
        foreach (System.Text.RegularExpressions.Match match in portRegex.Matches(result))
        {
            ports.Add(int.Parse(match.Groups[1].Value));
        }
        return ports;
    }

    public static async Task<string> ClearUnusedNetworks()
    {
        try
        {
            var arguments = $"network prune -f --filter until={DateTime.Now.AddHours(-1):s}";
            return await ExecDockerCommandAsync(arguments);
        }
        catch (Exception)
        {
            return "Already pruning";
        }
    }

    private static async Task<string> ExecDockerCommandAsync(string arguments)
    {
        string dockerCommand = "docker";

        Process process = new Process();
        process.StartInfo.FileName = dockerCommand;
        process.StartInfo.Arguments = arguments;
        process.StartInfo.UseShellExecute = false;
        process.StartInfo.RedirectStandardOutput = true;
        process.StartInfo.RedirectStandardError = true;
        process.StartInfo.CreateNoWindow = true;

        process.Start();
        string output = await process.StandardOutput.ReadToEndAsync();
        string error = await process.StandardError.ReadToEndAsync();

        await process.WaitForExitAsync();

        if (!string.IsNullOrEmpty(error))
        {
            throw new Exception(error);
        }
        return output.TrimEnd();
    }
}