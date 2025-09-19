using NUnit.Framework;
using System.Collections.Concurrent;
using System.IO;

namespace Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;

public static class TestLogOutput
{
    public static ConcurrentDictionary<string, string> FileLogHistory { get; set; } = new();

    public static async Task WriteFile(string path, string content)
    {
        await File.WriteAllTextAsync(path, content);
        FileLogHistory.TryAdd(TestContext.CurrentContext.Test.FullName, path);
    }

    public static async Task WriteToConsole(string testFullName)
    {
        if (!FileLogHistory.TryGetValue(testFullName, out var path))
        {
            return;
        }

        await foreach(var line in File.ReadLinesAsync(path))
        {
            await Console.Out.WriteLineAsync(line);
        }
    }
}