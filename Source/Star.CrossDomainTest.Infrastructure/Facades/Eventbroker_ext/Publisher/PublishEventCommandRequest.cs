using Star.Foundation.EventCore;
using Star.Foundation.Framework.Cqs;

namespace Star.CrossDomainTest.Infrastructure.Facades.Eventbroker_ext.Publisher;

public class PublishEventCommandRequest : IRequest
{
    public PublishEventCommandRequest(IEvent @event, Guid correlationId, ISecurityContext securityContext)
    {
        SecurityContext = securityContext;
        Event = @event;
        CorrelationId = correlationId;
    }

    public ISecurityContext SecurityContext { get; }
    public IEvent Event { get; }
    public Guid CorrelationId { get; }
}