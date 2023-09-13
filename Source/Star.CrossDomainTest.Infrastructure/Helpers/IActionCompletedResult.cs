namespace Star.CrossDomainTest.Infrastructure.Helpers;

public interface IActionCompletedResult
{
    Task WaitForAllEventsToComplete();
    Guid CorrelationId { get; }
}