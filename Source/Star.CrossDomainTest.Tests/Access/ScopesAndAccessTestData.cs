namespace Star.CrossDomainTest.Tests.Access;

public record ScopesAndAccessTestData
{
    public required Func<TestExecutor, Task> TestAction { get; init; }
    public required bool ShouldHaveAccess { get; init; }
    public required string TestCaseDescription { get; init; }
}
