using Star.CrossDomainTest.Common.Audit;

namespace Star.CrossDomainTest.TestDataBuilder.Audit;

public sealed class TestdatabuilderComplete : IAuditAction
{
    public static readonly TestdatabuilderComplete Instance = new();
    public string ActionName { get; } = nameof(TestdatabuilderComplete);
    private TestdatabuilderComplete() { }
}