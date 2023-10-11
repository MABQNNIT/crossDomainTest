using Microsoft.Extensions.DependencyInjection;
using Star.Foundation.EventCore;
using Star.Foundation.Framework.Cqs;
using Star.Foundation.Framework.Logging;
using Star.Foundation.Framework.Utilities.Correlation;
using Star.Foundation.TestFramework.Authorization;

namespace Star.CrossDomainTest.Infrastructure.Facades.Eventbroker;

public class EventBrokerTestContext : TestContextBase<EventBrokerImpersonatedTestContext, NoBatchJobFacade>
{
    public EventBrokerTestContext(TestContextArgs<NoBatchJobFacade> args)
        : base(args)
    {
    }

    public async Task<IActionCompletedResult> PublishEvent(IEvent @event)
    {
        var feature = ServiceProvider.GetRequiredService<ICommandFeature<PublishEventCommandRequest>>();
        await feature.Execute(new PublishEventCommandRequest(@event, new TestDataSecurityContext()));
        return new ServiceCallResult(Guid.Empty, null!, null!, null!);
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

public class IdentificationProvider : IIdentificationProvider
{
    public string GetIdentification(bool throwErrorOnInvalidFormat = true)
    {
        return string.Empty;
    }
}

public class CorrelationIdProvider : ICorrelationIdProvider
{
    private readonly Guid _correlationId = Guid.NewGuid();

    public Guid GetCorrelationId() => _correlationId;
}

public class CertificateSerialNumberResolver : ICertificateSerialNumberResolver
{
    public string GetCertificateSerialNumber()
    {
        return string.Empty;
    }
}

internal class StarStructuredEventMessageLogger : IEventMessageLogger
{
    private readonly ILogger<StarStructuredEventMessageLogger> _structuredLogger;

    public StarStructuredEventMessageLogger(ILogger<StarStructuredEventMessageLogger> structuredLogger)
    {
        _structuredLogger = structuredLogger;
    }

    public void LogEventMessage<TEvent>(EventMessageWay eventMessageWay, EventMessage<TEvent> eventMessage)
        where TEvent : class, IEvent
    {
        _structuredLogger.LogInformation("Message: {Way}: {@Message}", eventMessageWay, eventMessage);
    }

    public void LogException<TEvent>(EventMessageWay eventMessageWay, EventMessage<TEvent> eventMessage,
        Exception exception) where TEvent : class, IEvent
    {
        _structuredLogger.LogError(exception, "Exception on message: {Way}: {@Message}", eventMessageWay, eventMessage);
    }

    void IEventMessageLogger.LogEventProcessTime<TEvent>(TimeSpan duration, EventMessage<TEvent> eventMessage)
    {
        _structuredLogger.LogInformation("Message: {Duration}: {@Message}", (int)duration.TotalMilliseconds, eventMessage);
    }
}