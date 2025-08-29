using Star.CrossDomainTest.Common.Helpers;
using Star.CrossDomainTest.Common.Helpers.Container;
using Star.CrossDomainTest.Common.Helpers.Exceptions;
using Star.CrossDomainTest.Common.Helpers.Interfaces;

namespace Star.CrossDomainTest.Infrastructure.Facades;

public abstract class ImpersonatedTestContextBase<TFacades> : IImpersonatedTestContext where TFacades : IFacades
{
    private readonly ICorrelationIdCollector _correlationIdCollector;
    private readonly IContainerEnvironment _environment;
    private readonly IEventMonitor _eventMonitor;
    private readonly TFacades _facades;

    protected ImpersonatedTestContextBase(TFacades facades, IContainerEnvironment environment,
        IEventMonitor eventMonitor, ICorrelationIdCollector correlationIdCollector)
    {
        _facades = facades;
        _environment = environment;
        _eventMonitor = eventMonitor;
        _correlationIdCollector = correlationIdCollector;
    }

    public async Task<IServiceCallResult<T>> Call<T>(Func<TFacades, Task<T>> body)
    {
        var eventMonitorScope = await _eventMonitor.StartScope(_environment);
        var returnValue = await body(_facades);
        await eventMonitorScope.WaitForAllEventsToComplete();
        var correlationId = _correlationIdCollector.GetLatestCorrelationId();
        return new ServiceCallResult<T>(returnValue, correlationId);
    }

    public async Task<IServiceCallResult> Call(Func<TFacades, Task> body)
    {
        var eventMonitorScope = await _eventMonitor.StartScope(_environment);
        await body(_facades);
        await eventMonitorScope.WaitForAllEventsToComplete();
        var correlationId = _correlationIdCollector.GetLatestCorrelationId();
        return new ServiceCallResult(correlationId);
    }

    public async Task<IServiceCallResult> CallWithWait(Func<TFacades, Task> body)
    {
        var eventMonitorScope = await _eventMonitor.StartScope(_environment);
        await body(_facades);
        await eventMonitorScope.WaitForAllEventsToComplete();
        var correlationId = _correlationIdCollector.GetLatestCorrelationId();
        return new ServiceCallResult(correlationId);
    }

    public async Task ExpectErrorCode(int expectedErrorCode, Func<TFacades, Task> body)
    {
        try
        {
            await body(_facades);
            AssertFail($"Expected ErrorCode {expectedErrorCode} but no exception was thrown");
        }
        catch (ServiceCallFailedException ex)
        {
            if (ex.ErrorCode != expectedErrorCode)
            {
                AssertFail($"Expected ErrorCode {expectedErrorCode} but caught {ex.ErrorCode} instead");
            }
        }
        catch (Exception ex)
        {
            AssertFail($"Expected ErrorCode {expectedErrorCode} but caught the following exception instead: {ex}");
        }
    }

    private void AssertFail(string message)
    {
        throw new Exception(message);
    }
}