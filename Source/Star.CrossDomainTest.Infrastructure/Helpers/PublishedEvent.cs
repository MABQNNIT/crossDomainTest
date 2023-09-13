namespace Star.CrossDomainTest.Infrastructure.Helpers;

public record PublishedEvent(string FullName, Guid MessageId, Guid CorrelationId, StarApplication PublisherApplication);

