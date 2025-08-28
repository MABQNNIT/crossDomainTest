namespace Star.CrossDomainTest.Infrastructure.Helpers.Event;

public record EventConsumedResult(IEnumerable<PublishedEvent> PublishedEvents);

