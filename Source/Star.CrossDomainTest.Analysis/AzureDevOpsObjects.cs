namespace Star.CrossDomainTest.Analysis;

internal record BuildInfo
{
    public required string Status { get; set; }
    public int Id { get; set; }
    public required string Result { get; set; }
    public required string Url { get; set; }
}

internal record PipelineBuilds
{
    public int Count { get; set; }
    public List<BuildInfo> Value { get; set; } = [];
}

internal record TestResultInfo
{
    public int Id { get; set; }
    public required string Outcome { get; set; }
    public required TestRun TestRun { get; set; }
    public string? ErrorMessage { get; set; }
    public string? AutomatedTestName { get; set; }
    public string? StackTrace { get; set; }
    public TestResultBuildInfo? Build { get; set; }
}

internal record TestResultBuildInfo
{
    public required string Id { get; set; }
    public required string Url { get; set; }
}

internal record TestRun
{
    public required string Id { get; set; }
}

internal record ResultDetailsByBuild
{
    public List<ResultsGroup> ResultsForGroup { get; set; } = [];
}

internal record ResultsGroup
{
    public List<TestResultInfo> Results { get; set; } = [];
}