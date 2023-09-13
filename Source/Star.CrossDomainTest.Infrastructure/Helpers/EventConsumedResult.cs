namespace Star.CrossDomainTest.Infrastructure.Helpers;

public record EventConsumedResult(IEnumerable<PublishedEvent> PublishedEvents);

