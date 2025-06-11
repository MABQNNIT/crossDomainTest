using Castle.DynamicProxy;

namespace Star.CrossDomainTest.TestDataBuilder.PersonaProviderLogic;

internal class InvocationLoggerInterceptor<T> : IInterceptor where T : class
{
    private readonly List<MethodInvocation> _invocations = new();
    private T? _builderInstance = null;

    public void Intercept(IInvocation invocation)
    {
        _invocations.Add(new MethodInvocation
        {
            Method = invocation.Method,
            Arguments = invocation.Arguments
        });

        if (invocation.Method.ReturnType == typeof(void))
        {
            return;
        }

        if (invocation.Method.ReturnType == typeof(T))
        {
            invocation.ReturnValue = _builderInstance;
            return;
        }
    }

    public void SetBuilderInstance(T instance)
    {
        _builderInstance = instance;
    }

    public List<MethodInvocation> GetInvocations() => _invocations;
}
