using Star.Foundation.Framework.Logging.Audit;

namespace Star.CrossDomainTest.Common.Audit
{
    public sealed class TestdatabuilderStarted : IAuditAction
    {
        public static readonly TestdatabuilderStarted Instance = new();
        public string ActionName => nameof(TestdatabuilderStarted);
        private TestdatabuilderStarted() { }
    }
}
