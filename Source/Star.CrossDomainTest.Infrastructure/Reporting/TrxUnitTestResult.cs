namespace Star.CrossDomainTest.Infrastructure.Reporting;

public record TrxUnitTestResult(string TestName, string OwningTeam, string Message, TrxResultStatus Status);