using Star.CrossDomainTest.Common.Audit;

namespace Star.CrossDomainTest.TestDataBuilder.Audit
{
    public sealed class TestdatabuilderStarted : IAuditAction
    {
        public static readonly TestdatabuilderStarted Instance = new();
        public string ActionName { get; } = nameof(TestdatabuilderStarted);
        private TestdatabuilderStarted() { }
    }
}
