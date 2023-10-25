namespace Star.CrossDomainTest.Infrastructure.Facades;

public abstract class ImpersonatedTestContextBase<TFacades> : IImpersonatedTestContext where TFacades : IFacades
{
    private readonly TFacades _facades;
    private readonly IContainerEnvironmentBuilder _environment;
    private readonly Func<IContainerEnvironmentBuilder, IBusinessDomainEnvironment> _selector;
    private readonly IEventMonitor _eventMonitor;
    private readonly ICorrelationIdCollector _correlationIdCollector;

    protected ImpersonatedTestContextBase(TFacades facades, IContainerEnvironmentBuilder environment, Func<IContainerEnvironmentBuilder, IBusinessDomainEnvironment> selector, IEventMonitor eventMonitor, ICorrelationIdCollector correlationIdCollector)
    {
        _facades = facades;
        _environment = environment;
        _selector = selector;
        _eventMonitor = eventMonitor;
        _correlationIdCollector = correlationIdCollector;
    }

    public async Task<IServiceCallResult<T>> Call<T>(Func<TFacades, Task<T>> body)
    {
        T returnValue = await body(_facades);
        Guid correlationId = _correlationIdCollector.GetLatestCorrelationId();
        return new ServiceCallResult<T>(returnValue, correlationId, _eventMonitor, _environment, _selector);
    }

    public async Task<IServiceCallResult> Call(Func<TFacades, Task> body)
    {
        await body(_facades);
        Guid correlationId = _correlationIdCollector.GetLatestCorrelationId();
        return new ServiceCallResult(correlationId, _eventMonitor, _environment, _selector);
    }

    public async Task ExpectErrorCode(int expectedErrorCode, Func<TFacades, Task> body)
    {
        try
        {
            await body(_facades);
            AssertFail($"Expected ErrorCode {expectedErrorCode} but no exception was thrown");
            return;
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

    private void AssertFail(string message) => throw new Exception(message);
}