namespace Star.CrossDomainTest.Analysis;

internal record Parameters(string ApiToken, int PipelineId, DateTime FromDate, DateTime ToDate, string Branch);