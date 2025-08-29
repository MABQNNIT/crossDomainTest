using Star.Foundation.Framework.Security;

namespace Star.CrossDomainTest.Common.Helpers.Event;

public record PublishedEvent(string FullName, Guid MessageId, Guid CorrelationId, StarApplication PublisherApplication);

