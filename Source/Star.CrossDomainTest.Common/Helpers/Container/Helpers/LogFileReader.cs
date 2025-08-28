using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.LogValidation.Ecs;
using Star.CrossDomainTest.Infrastructure.Helpers.EventMonitor;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.Helpers;

internal class LogFileReader : ILogReader
{
    private readonly IContainer _container;
    private readonly IReadOnlyDictionary<string, string> _configurationVariables;

    public LogFileReader(IContainer container, IReadOnlyDictionary<string, string> configurationVariables)
    {
        _container = container;
        _configurationVariables = configurationVariables;
    }

    public async Task<string> ReadLogRaw()
    {
        var logPath = _configurationVariables["LOG_FILE_PATH"];
        _configurationVariables.TryGetValue("LOG_FILE_NAME", out var logFileName);

        logPath += logFileName;

        if (logPath is null) throw new InvalidOperationException("LOG_FILE_PATH environment variable is not set");

        var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(logPath);
        var formattedDate = DateTime.Now.ToString("yyyyMMdd");
        var fileBytes = await _container.ReadFileAsync($"/app/starlogs/{fileNameWithoutExtension}{formattedDate}.log");
        return Encoding.UTF8.GetString(fileBytes);
    }

    public async Task<IEnumerable<string>> ReadLogLines(params LogLevel[] levels)
    {
        var logPath = _configurationVariables["LOG_FILE_PATH"];
        _configurationVariables.TryGetValue("LOG_FILE_NAME", out var logFileName);

        logPath += logFileName;

        if (logPath is null) throw new InvalidOperationException("LOG_FILE_PATH environment variable is not set");

        string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(logPath);
        string formattedDate = DateTime.Now.ToString("yyyyMMdd");
        var fileBytes = await _container.ReadFileAsync($"/app/starlogs/{fileNameWithoutExtension}{formattedDate}.log");
        string content = Encoding.UTF8.GetString(fileBytes);

        var logLines = content.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);

        var logEntries = from le in logLines
                         let logEntry = JsonSerializer.Deserialize<EcsLogEntry>(le, GetOptions())
                         where levels.Length == 0 || levels.Contains(Enum.Parse<LogLevel>(logEntry.LogLevel))
                         select le;

        return logEntries;
    }

    public async Task<IEnumerable<T>> ReadLogLines<T>(params LogLevel[] levels)
    {
        var lines = await ReadLogLines(levels);
        return lines.Select(x => JsonSerializer.Deserialize<T>(x, GetOptions()))!;
    }

    private static JsonSerializerOptions GetOptions()
    {
        return new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
    }
}