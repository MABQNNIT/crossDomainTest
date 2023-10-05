using Star.Foundation.EventCore;
using Star.Foundation.Framework.Cqs.Decorators.EventBrokerPublisher;
using Star.Foundation.Framework.Cqs;

namespace Star.CrossDomainTest.Infrastructure.Facades.Eventbroker;

public class A : ISecurityContextProvider
{
    public ISecurityContext GetSecurityContext()
    {
        throw new NotImplementedException();
    }
}
public class PublishEventCommandFeature : ICommandFeature<PublishEventCommandRequest>
{
    private readonly IEventBrokerEnqueuer _eventBrokerEnqueuer;

    public PublishEventCommandFeature(IEventBrokerEnqueuer eventBrokerEnqueuer)
    {
        _eventBrokerEnqueuer = eventBrokerEnqueuer;
    }

    public Task Execute(PublishEventCommandRequest request)
    {
        _eventBrokerEnqueuer.Enqueue(request.Event);
        return Task.CompletedTask;
    }
}

public class PublishEventCommandRequest : IRequest
{
    public PublishEventCommandRequest(IEvent @event, ISecurityContext securityContext)
    {
        SecurityContext = securityContext;
        Event = @event;
    }

    public ISecurityContext SecurityContext { get; }
    public IEvent Event { get; }
}