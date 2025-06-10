namespace Star.CrossDomainTest.Infrastructure.Reporting;

public record TrxParseResult(ICollection<TrxUnitTestResult> Results)
{
    public IEnumerable<TrxUnitTestResult> GetPassed() => Results.Where(x => x.Status == TrxResultStatus.Passed);
    public IEnumerable<TrxUnitTestResult> GetFailed() => Results.Where(x => x.Status == TrxResultStatus.Failed);
    public IEnumerable<TrxUnitTestResult> GetIgnored() => Results.Where(x => x.Status == TrxResultStatus.NotExecuted);

    public string PrettyPrintAsMarkDown(string? testEnvironmentName, string pipelineUrl)
    {
        int skippedCount = GetPassed().Count();
        int failedCount = GetFailed().Count();
        int parsedCount = GetIgnored().Count();
        var sb = new StringBuilder();
        sb.AppendLine($"*Environment:* {testEnvironmentName}");
        sb.AppendLine($"[Build link]({pipelineUrl}) ");
        sb.AppendLine($"*Parsed:* {parsedCount}");
        sb.AppendLine($"*Skipped:* {skippedCount}");
        sb.AppendLine($"*Failed:* {failedCount}");
        sb.AppendLine();
        
        var errorGroups = GetFailed()
            .GroupBy(r => r.OwningTeam)
            .OrderBy(g => g.Key)
            .ToList();

        if (!errorGroups.Any())
        {
            sb.AppendLine("_No errors found._");
        }
        else
        {
            sb.AppendLine("*Errors grouped by owner:*");
            foreach (var group in errorGroups)
            {
                sb.AppendLine($"> *{group.Key}* ({group.Count()}):");
                foreach (var result in group)
                {
                    sb.AppendLine($"• `{result.TestName}`: {result.Message}");
                }
                sb.AppendLine();
            }
        }
        return sb.ToString();
    }
}