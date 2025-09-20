using Star.Foundation.Framework.Logging.Audit;

namespace Star.CrossDomainTest.TestDataBuilder.Audit;

public sealed class TestdatabuilderComplete : IAuditAction
{
    public static readonly TestdatabuilderComplete Instance = new();
    public string ActionName => nameof(TestdatabuilderComplete);
    private TestdatabuilderComplete() { }
}