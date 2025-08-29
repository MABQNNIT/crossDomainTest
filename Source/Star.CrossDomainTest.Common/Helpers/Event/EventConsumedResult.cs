namespace Star.CrossDomainTest.Common.Helpers.Event;

public record EventConsumedResult(IEnumerable<PublishedEvent> PublishedEvents);

