namespace Star.CrossDomainTest.Infrastructure.Helpers;

internal class ServiceCallResult : IServiceCallResult
{
    private readonly IEventMonitor _eventMonitor;
    private readonly IContainerEnvironmentBuilder _environment;
    private readonly Func<IContainerEnvironmentBuilder, IBusinessDomainEnvironment> _selector;

    public ServiceCallResult(Guid correlationId, IEventMonitor eventMonitor, IContainerEnvironmentBuilder environment, Func<IContainerEnvironmentBuilder, IBusinessDomainEnvironment> selector)
    {
        CorrelationId = correlationId;
        _eventMonitor = eventMonitor;
        _environment = environment;
        _selector = selector;
    }

    public Guid CorrelationId { get; }

    public async Task WaitForAllEventsToComplete()
    {
        WebApiContainer? container = _selector(_environment).GetWebApi().WebApi;
        if (container is not null)
        {
            await _eventMonitor.WaitForAllEventsToComplete(container, _environment, CorrelationId);
        }
    }
}

internal class ServiceCallResult<T> : ServiceCallResult, IServiceCallResult<T>
{
    public ServiceCallResult(T returnValue, Guid correlationId, IEventMonitor eventMonitor, IContainerEnvironmentBuilder environment, Func<IContainerEnvironmentBuilder, IBusinessDomainEnvironment> getWebApiContainer)
        : base(correlationId, eventMonitor, environment, getWebApiContainer)
    {
        ReturnValue = returnValue;
    }

    public T ReturnValue { get; }
}
