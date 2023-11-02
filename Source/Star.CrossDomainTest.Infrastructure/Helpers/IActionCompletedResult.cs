namespace Star.CrossDomainTest.Infrastructure.Helpers;

public interface IActionCompletedResult
{
    Guid CorrelationId { get; }
}