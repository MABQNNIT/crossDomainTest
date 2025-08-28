namespace Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;

public interface IServiceCallResult : IActionCompletedResult
{
}

public interface IServiceCallResult<T> : IServiceCallResult
{
    public T ReturnValue { get; }
}
