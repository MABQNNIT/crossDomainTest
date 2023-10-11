using Star.Foundation.Framework.Cqs.BatchJob;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

internal class BatchJobCompletedResult : IBatchJobResult
{
    private readonly IEventMonitor _eventMonitor;
    private readonly IContainerEnvironmentBuilder _environment;
    private readonly string _stdOut;

    public BatchJobCompletedResult(IEventMonitor eventMonitor, ReturnCode returnCode, Guid correlationId, IContainerEnvironmentBuilder environment, string stdOut)
    {
        _eventMonitor = eventMonitor;
        ReturnCode = returnCode;
        CorrelationId = correlationId;
        _environment = environment;
        _stdOut = stdOut;
    }

    public ReturnCode ReturnCode { get; }

    public Guid CorrelationId { get; }

    public async Task WaitForAllEventsToComplete()
    {
        await _eventMonitor.WaitForAllEventsToComplete(_stdOut, _environment, CorrelationId);
    }
}

internal class EventPublishedResult : IBatchJobResult
{
    private readonly IEventMonitor _eventMonitor;
    private readonly IContainerEnvironmentBuilder _environment;
    private readonly string _stdOut;

    public EventPublishedResult(IEventMonitor eventMonitor, ReturnCode returnCode, Guid correlationId, IContainerEnvironmentBuilder environment, string stdOut)
    {
        _eventMonitor = eventMonitor;
        ReturnCode = returnCode;
        CorrelationId = correlationId;
        _environment = environment;
        _stdOut = stdOut;
    }

    public ReturnCode ReturnCode { get; }

    public Guid CorrelationId { get; }

    public async Task WaitForAllEventsToComplete()
    {
        await _eventMonitor.WaitForPublishedEvent()
    }
}
