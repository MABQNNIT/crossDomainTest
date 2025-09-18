using Star.CrossDomainTest.Common.Audit;

namespace Star.CrossDomainTest.Teleporter.Audit;

public sealed class UploadSnapshot : IAuditAction
{
    public static readonly UploadSnapshot Instance = new();
    public string ActionName { get; } = nameof(UploadSnapshot);
    private UploadSnapshot() { }
}