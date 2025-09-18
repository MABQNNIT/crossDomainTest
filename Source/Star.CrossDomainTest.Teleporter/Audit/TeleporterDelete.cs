using Star.CrossDomainTest.Common.Audit;

namespace Star.CrossDomainTest.Teleporter.Audit;

public sealed class TeleporterDelete : IAuditAction
{
    public static readonly TeleporterDelete Instance = new();
    public string ActionName { get; } = nameof(TeleporterDelete);
    private TeleporterDelete() { }
}