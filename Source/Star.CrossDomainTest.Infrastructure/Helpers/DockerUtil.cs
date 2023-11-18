using System.Diagnostics;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

internal static class DockerUtil
{
    public static Task<string> GetImageShaAsync(string containerName)
    {
        string arguments = $"inspect --format='{{{{.Image}}}}' {containerName}";

        return ExecDockerCommandAsync(arguments);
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