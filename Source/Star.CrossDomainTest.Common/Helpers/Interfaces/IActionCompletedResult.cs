namespace Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;

public interface IActionCompletedResult
{
    Guid CorrelationId { get; }
}