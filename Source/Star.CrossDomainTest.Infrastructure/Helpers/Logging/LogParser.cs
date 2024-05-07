namespace Star.CrossDomainTest.Infrastructure.Helpers.Logging;

internal static class LogParser
{
    private static readonly Regex Regex = new(@"^([a-z]{4}): ");
    private static readonly Dictionary<string, Severity> SeverityMap = new()
    {
        { "dbug", Severity.Debug },
        { "fail", Severity.Fail },
        { "info", Severity.Info },
        { "warn", Severity.Warning },
    };

    public static IEnumerable<LogEntry> Parse(string input)
    {
        var lines = input.GetLines();

        Severity? currentSeverity = null;
        StringBuilder builder = new StringBuilder();

        foreach (var line in lines)
        {
            var match = Regex.Match(line);
            if (match.Success)
            {
                if (currentSeverity.HasValue)
                {
                    yield return new LogEntry(currentSeverity.Value, builder.ToString());
                    builder.Clear();
                }

                currentSeverity = SeverityMap[match.Groups[1].Value];
                builder.AppendLine(line.Substring(6)); // De første 6 tegn er reserveret til severity fx "fail: ". Alt efter de første 6 tegn er en del af 
            }
            else
            {
                builder.AppendLine(line.TrimStart());
            }
        }

        if (currentSeverity.HasValue)
        {
            yield return new LogEntry(currentSeverity.Value, builder.ToString());
        }
    }
}
