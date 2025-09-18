using Star.CrossDomainTest.Common.Audit;

namespace Star.CrossDomainTest.Teleporter.Audit
{
    public sealed class TeleporterExport : IAuditAction
    {
        public static readonly TeleporterExport Instance = new();
        public string ActionName { get; } = nameof(TeleporterExport);
        private TeleporterExport() { }
    }
}
