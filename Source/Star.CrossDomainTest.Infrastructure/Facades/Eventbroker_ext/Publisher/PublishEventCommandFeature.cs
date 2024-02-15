using Star.Foundation.Framework.Cqs;
using Star.Foundation.Framework.Cqs.Decorators.EventBrokerPublisher;

namespace Star.CrossDomainTest.Infrastructure.Facades.Eventbroker_ext.Publisher;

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