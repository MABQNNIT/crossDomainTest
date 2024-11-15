using Star.CrossDomainTest.Analysis;
using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

// Read .env file to get token
Console.WriteLine("Loading .env file");
var parameters = LoadParameters();

var serializerOptions = new JsonSerializerOptions
{
    PropertyNameCaseInsensitive = true,
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    WriteIndented = true,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
};

using var client = new HttpClient();
client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
    "Basic",
    Convert.ToBase64String(Encoding.ASCII.GetBytes($":{parameters.ApiToken}")));

Console.WriteLine($"Getting all completed pipeline builds from pipeline id {parameters.PipelineId} on branch {parameters.Branch} in the period {parameters.FromDate}-{parameters.ToDate}");

var pipelineResult = await Query<PipelineBuilds>(client, ApiEndpoints.GetBuildsEndpoint(parameters), serializerOptions);

if (pipelineResult is null)
{
    Console.WriteLine("Found no builds. Exiting");
    return;
}

var buildInfos = pipelineResult.Value.Where(v => v.Status == "completed").ToList();

var totalBuildsCount = buildInfos.Count;

Console.WriteLine("Filtering for failed builds");

var failedBuildInfos = buildInfos.Where(bi => bi.Result != "succeeded").ToList();
var failedBuildsCount = failedBuildInfos.Count;
var successBuildsCount = buildInfos.Where(bi => bi.Result == "succeeded").ToList().Count;
var othersCount = totalBuildsCount - failedBuildsCount - successBuildsCount;

Console.WriteLine("Getting test run info for failed builds");

List<TestResultInfo> failedTestRuns = [];
foreach (var buildId in failedBuildInfos.Select(bi => bi.Id))
{
    var resultDetails =await Query<ResultDetailsByBuild>(client, ApiEndpoints.GetTestResultByBuildIdEndpoint(buildId), serializerOptions);
    if (resultDetails is null)
    {
        Console.WriteLine($"Found no test result details for build id {buildId}. Skipping");
        continue;
    }

    failedTestRuns.AddRange(resultDetails.ResultsForGroup.SelectMany(rg => rg.Results.Where(r => r.Outcome == "Failed")));
}

Console.WriteLine("Getting error messages for failed tests");

List<TestResultInfo> failedTestRunErrors = [];
foreach (var failedTestRun in failedTestRuns)
{
    var testRun = await Query<TestResultInfo>(client, ApiEndpoints.GetTestRunDetails(failedTestRun.TestRun.Id, failedTestRun.Id), serializerOptions);
    if (testRun is null)
    {
        Console.WriteLine($"Found no error message for test {failedTestRun.Id}. Skipping");
        continue;
    }

    failedTestRunErrors.Add(testRun);
}

var errorKeyRegex = new Regex(@"(.*)\s:");
var groupedByError = failedTestRunErrors.ToLookup(r =>
{
    var key = errorKeyRegex.Match(r.ErrorMessage!).Groups[1].Value;
    if (string.IsNullOrEmpty(key))
        key = r.ErrorMessage!;
    return key;
});
var groupedByTest = failedTestRunErrors.ToLookup(r => r.AutomatedTestName!);
var groupedByBuilds = failedTestRunErrors.ToLookup(r => r.Build!.Id);

var analysis = new
{
    Parameters = new { parameters.FromDate, parameters.ToDate, parameters.Branch },
    TotalBuilds = totalBuildsCount,
    SuccessBuilds = successBuildsCount,
    SuccessRate = $"{(double)successBuildsCount / totalBuildsCount * 100:N2}%",
    FailedBuilds = failedBuildsCount,
    FailureRate = $"{(double)failedBuildsCount / totalBuildsCount * 100:N2}%",
    OthersBuild = othersCount,
    OthersRate = $"{(double)othersCount / totalBuildsCount * 100:N2}%",
    ErrorMessageCategories = groupedByError.Count,
    ErrorMessages = groupedByError.ToDictionary(
        g => g.Key,
        g => new
        {
            Count = g.Count(),
            Details = g.Select(gval => new
            {
                gval.ErrorMessage,
                Test = gval.AutomatedTestName,
                BuildId = gval.Build!.Id,
                LinkToBuild = GetBuildResultUrl(gval.Build!.Id),
                TestRunId = gval.TestRun.Id,
                StackTrace = g.Key.Contains("Docker") ? gval.StackTrace : (string)null
            })
        }),
    UniqueFailingTests = groupedByTest.Count,
    FailingTests = groupedByTest.Select(g => new { Test = g.Key, Count = g.Count() }).OrderByDescending(g => g.Count),
    FailingBuilds = groupedByBuilds.ToDictionary(g => g.Key, g => new
    {
        FailedTests = g.Count(),
        LinkToBuild = GetBuildResultUrl(g.First().Build!.Id),
        ErrorMessages = g.Select(s => new { s.ErrorMessage, Test = s.AutomatedTestName })
    })
};

var analysisJson = JsonSerializer.Serialize(analysis, analysis.GetType(), serializerOptions);

await File.WriteAllTextAsync("analysis.json", analysisJson);
Console.WriteLine(analysisJson);

static Parameters LoadParameters()
{
    var lines = File.ReadAllLines(".env");
    var envParameters = new Dictionary<string, object?>();
    foreach (var line in lines)
    {
        var paramPair = line.Split('=', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (paramPair.Length > 0)
        {
            envParameters[paramPair[0]] = paramPair.Length == 2 ? paramPair[1] : null;
        }
    }

    string apiToken = envParameters["apiToken"] as string ?? throw new Exception("Api token is required. Please add it to the .env file");
    int pipelineId = int.Parse(envParameters["pipelineId"] as string ?? throw new Exception("Pipeline id is required. Please add it to the .env file"));
    DateTime fromDate = DateTime.ParseExact(envParameters["fromDate"] as string ?? throw new Exception("From date is required. Please add it to the .env file"), "yyyyMMdd", CultureInfo.InvariantCulture);
    DateTime toDate = envParameters["toDate"] != null ? DateTime.ParseExact((string)envParameters["toDate"], "yyyyMMdd", CultureInfo.InvariantCulture) : DateTime.Now;
    toDate = toDate.Date.AddDays(1).AddSeconds(-1);
    string branch = envParameters["branch"] as string ?? throw new Exception("Branch is required. Please add it to the .env file");

    return new Parameters(apiToken, pipelineId, fromDate, toDate, branch);
}

static async Task<T?> Query<T>(HttpClient client, Uri uri, JsonSerializerOptions serializerOptions) where T : class
{
    Console.WriteLine($"Querying {uri.AbsoluteUri}");
    var response = await client.GetAsync(uri, CancellationToken.None);

    if (!response.IsSuccessStatusCode)
    {
        throw new Exception("Failed query. Check the PAT's permissions and the url exists in the Azure DevOps API");
    }

    var json = await response.Content.ReadAsStringAsync();
    var result = JsonSerializer.Deserialize<T>(json, serializerOptions);

    if (result is null)
    {
        Console.WriteLine("Found no result");
    }

    return result;
}

static string GetBuildResultUrl(string buildId) => "https://dev.azure.com/STARPLATFORM/STAR/_build/results?buildId=" + buildId;