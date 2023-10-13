namespace Star.CrossDomainTest.Infrastructure.Helpers;

public interface IServiceCallResult : IActionCompletedResult
{
}

public interface IServiceCallResult<T> : IServiceCallResult
{
    public T ReturnValue { get; }
}
