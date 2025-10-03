using Star.Foundation.Framework.Logging.Audit;

namespace Star.CrossDomainTest.Common.Teleporter.Audit;

public sealed class TeleporterDelete : IAuditAction
{
    public static readonly TeleporterDelete Instance = new();
    public string ActionName => nameof(TeleporterDelete);
    private TeleporterDelete() { }
}