namespace Star.CrossDomainTest.Common.Audit;

public record AuditMessage<T>(string? CivilRegistrationIdentifier, T Details);