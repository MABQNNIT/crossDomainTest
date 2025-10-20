using Star.Foundation.Framework.Logging.Audit;

namespace Star.CrossDomainTest.Common.Teleporter.Audit
{
    public sealed class TeleporterExport : IAuditAction
    {
        public static readonly TeleporterExport Instance = new();
        public string ActionName => nameof(TeleporterExport);
        private TeleporterExport() { }
    }
}
