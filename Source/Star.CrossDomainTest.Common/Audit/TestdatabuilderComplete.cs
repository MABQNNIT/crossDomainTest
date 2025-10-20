using Star.Foundation.Framework.Logging.Audit;

namespace Star.CrossDomainTest.Common.Audit;

public sealed class TestdatabuilderComplete : IAuditAction
{
    public static readonly TestdatabuilderComplete Instance = new();
    public string ActionName => nameof(TestdatabuilderComplete);
    private TestdatabuilderComplete() { }
}