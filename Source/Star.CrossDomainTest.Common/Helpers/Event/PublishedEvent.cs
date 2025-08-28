using Star.Foundation.Framework.Security;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Event;

public record PublishedEvent(string FullName, Guid MessageId, Guid CorrelationId, StarApplication PublisherApplication);

