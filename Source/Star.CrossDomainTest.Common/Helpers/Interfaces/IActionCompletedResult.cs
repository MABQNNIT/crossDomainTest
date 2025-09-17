namespace Star.CrossDomainTest.Common.Helpers.Interfaces;

public interface IActionCompletedResult
{
    Guid CorrelationId { get; }
}