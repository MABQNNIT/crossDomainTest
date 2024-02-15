using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Facades.Eventbroker_ext.Publisher;
using Star.CrossDomainTest.Infrastructure.Helpers.Event;
using Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.EventCore;
using Star.Foundation.Framework.Cqs;
using Star.Foundation.Framework.Utilities.Correlation;
using Star.Foundation.TestFramework.Authorization;

namespace Star.CrossDomainTest.Infrastructure.Facades.Eventbroker_ext;

public class EventBrokerTestContext : TestContextBase<EventBrokerImpersonatedTestContext, NoBatchJobFacade>
{
    public EventBrokerTestContext(TestContextArgs<NoBatchJobFacade> args)
        : base(args)
    {
    }

    public async Task<IActionCompletedResult> PublishEvent(IEvent @event, bool waitForEventsToComplete = true)
    {
        ICommandFeature<PublishEventCommandRequest> feature = ServiceProvider.GetRequiredService<ICommandFeature<PublishEventCommandRequest>>();
        IEventMonitor eventMonitor = ServiceProvider.GetRequiredService<IEventMonitor>();

        ICorrelationIdProvider correlationIdProvider = ServiceProvider.GetRequiredService<ICorrelationIdProvider>();

        PublishEventCommandRequest request = new PublishEventCommandRequest(@event, correlationIdProvider.GetCorrelationId(), new TestDataSecurityContext());

        await feature.Execute(request);

        INotificationReader notificationReader = ServiceProvider.GetRequiredService<INotificationReader>();
        string text = notificationReader.GetAllText();

        Guid correlationId = correlationIdProvider.GetCorrelationId();
        await eventMonitor.WaitForAllEventsToComplete(text, Environment, correlationId, waitForEventsToComplete);

        return new EventPublishedResult(correlationId);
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