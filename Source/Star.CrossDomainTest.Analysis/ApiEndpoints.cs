using static System.Net.WebRequestMethods;

namespace Star.CrossDomainTest.Analysis;

internal static class ApiEndpoints
{
    public static Uri GetBuildsEndpoint(Parameters parameters)
    {
        var url = string.Format(
            "https://dev.azure.com/STARPLATFORM/STAR/_apis/build/builds?api-version=7.1&definitions={0}&minTime={1}&maxTime={2}&branchName=refs/heads/{3}",
            parameters.PipelineId,
            parameters.FromDate.ToString("O"),
            parameters.ToDate.ToString("O"),
            parameters.Branch);
        return new Uri(url);
    }

    public static Uri GetTestResultByBuildIdEndpoint(int id)
    {
        var url = $"https://dev.azure.com/STARPLATFORM/STAR/_apis/test/resultdetailsbybuild?buildId={id}";
        return new Uri(url);
    }

    public static Uri GetTestRunDetails(string runId, int testResultId)
    {
        var url = $"https://vstmr.dev.azure.com/STARPLATFORM/STAR/_apis/testresults/runs/{runId}/results/{testResultId}?api-version=7.1-preview.2";
        return new Uri(url);
    }
}
