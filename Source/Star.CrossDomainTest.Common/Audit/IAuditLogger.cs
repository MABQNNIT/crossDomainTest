namespace Star.CrossDomainTest.Common.Audit;

public interface IAuditLogger
{
    void Audit<T>(IAuditAction action, IEnumerable<AuditMessage<T>> messages);
    void Audit<T>(IAuditAction action, AuditMessage<T> message);
}