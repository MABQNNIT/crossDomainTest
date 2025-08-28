using Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

public class ServiceCallResult : IServiceCallResult
{
    public ServiceCallResult(Guid correlationId)
    {
        CorrelationId = correlationId;
    }

    public Guid CorrelationId { get; }
}

public class ServiceCallResult<T> : ServiceCallResult, IServiceCallResult<T>
{
    public ServiceCallResult(T returnValue, Guid correlationId)
        : base(correlationId)
    {
        ReturnValue = returnValue;
    }

    public T ReturnValue { get; }
}
