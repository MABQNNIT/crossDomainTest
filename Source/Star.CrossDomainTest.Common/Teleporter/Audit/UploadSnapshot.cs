using Star.Foundation.Framework.Logging.Audit;

namespace Star.CrossDomainTest.Common.Teleporter.Audit;

public sealed class UploadSnapshot : IAuditAction
{
    public static readonly UploadSnapshot Instance = new();
    public string ActionName => nameof(UploadSnapshot);
    private UploadSnapshot() { }
}