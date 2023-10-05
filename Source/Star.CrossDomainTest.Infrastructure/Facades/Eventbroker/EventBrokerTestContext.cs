using Microsoft.Extensions.DependencyInjection;
using Star.Foundation.EventCore;
using Star.Foundation.Framework.Cqs;
using Star.Foundation.TestFramework.Authorization;

namespace Star.CrossDomainTest.Infrastructure.Facades.Eventbroker;

public class EventBrokerTestContext : TestContextBase<EventBrokerImpersonatedTestContext, NoBatchJobFacade>
{
    public EventBrokerTestContext(TestContextArgs<NoBatchJobFacade> args)
        : base(args)
    {
    }

    public async Task PublishEvent(IEvent @event)
    {
        var feature = ServiceProvider.GetRequiredService<ICommandFeature<PublishEventCommandRequest>>();
        await feature.Execute(new PublishEventCommandRequest(@event, new TestDataSecurityContext()));
    }

    protected override EventBrokerImpersonatedTestContext Create(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
    {
        return new EventBrokerImpersonatedTestContext(securityContext);
    }

    protected override string GetConnectionString()
    {
        throw new NotSupportedException();
    }

    protected override IEnumerable<EventReceiverContainer?> EventReceiverContainers { get; } = Enumerable.Empty<EventReceiverContainer?>();
}