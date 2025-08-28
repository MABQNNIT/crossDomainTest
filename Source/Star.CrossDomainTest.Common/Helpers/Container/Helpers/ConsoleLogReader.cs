using System.Text.Json;
using Microsoft.Extensions.Logging;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.LogValidation.Ecs;
using Star.CrossDomainTest.Infrastructure.Helpers.EventMonitor;
using Star.Foundation.Framework.Configuration;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.Helpers;

internal class ConsoleLogReader : ILogReader
{
    private readonly IContainer _container;
    private readonly bool _jsonFormatEnabled;
    private static readonly string[] separators = ["\r\n", "\r", "\n"];

    public ConsoleLogReader(IContainer container, IReadOnlyDictionary<string, string> configurationVariables)
    {
        _container = container;
        if (bool.TryParse(configurationVariables[$"FeatureManagement__{FeatureFlags.EnableJsonConsoleFormat}"], out var flag))
        {
            _jsonFormatEnabled = flag;
        }
    }

    public async Task<string> ReadLogRaw()
    {
        var (Stdout, Stderr) = await _container.GetLogsAsync(timestampsEnabled: false);
        return $"{Stdout}\n{Stderr}";
    }

    public async Task<IEnumerable<T>> ReadLogLines<T>(params LogLevel[] levels)
    {
        var lines = await ReadLogLines(levels);
        var serializerOptions = GetOptions();
        return lines.Select(x => JsonSerializer.Deserialize<T>(x, serializerOptions))!;
    }

    public async Task<IEnumerable<string>> ReadLogLines(params LogLevel[] levels)
    {
        if (!_jsonFormatEnabled)
        {
            throw new NotSupportedException($"Reading logs require Json format to be switched on. Please enable for this test by setting FeatureManagement__{FeatureFlags.EnableJsonConsoleFormat} to true in the container environment variables");
        }

        var content = await ReadLogRaw();

        var logLines = content.Split(separators, StringSplitOptions.RemoveEmptyEntries);
        var serializerOptions = GetOptions();

        return logLines.Where(le =>
        {
            if (IsTextEntry(le))
            {
                return false;
            }

            var entry = JsonSerializer.Deserialize<EcsLogEntry>(le, serializerOptions);
            return EntryHasRequiredLogLevel(entry, levels);
        });
    }

    private static bool EntryHasRequiredLogLevel(EcsLogEntry? entry, LogLevel[] levels)
    {
        return entry is not null && (levels.Length == 0 || levels.Contains(Enum.Parse<LogLevel>(entry.LogLevel)));
    }

    private static bool IsTextEntry(string le)
    {
        return !le.StartsWith('{');
    }

    private static JsonSerializerOptions GetOptions()
    {
        return new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
    }
}