using Castle.DynamicProxy;

namespace Star.CrossDomainTest.WebApp2.BusinessLogic.PersonaLogic;

public class InvocationLoggerInterceptor<T> : IInterceptor where T : class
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

        //if (_returnValuesByType.TryGetValue(invocation.Method.ReturnType, out var returnValue))
        //{
        //    invocation.ReturnValue = returnValue;
        //}
        //else
        //{
        //    invocation.ReturnValue = GetDefault(invocation.Method.ReturnType);
        //}
    }

    public void SetBuilderInstance(T instance)
    {
        _builderInstance = instance;
    }

    //public void EnableReturnsSelf(Type builderType, object instance)
    //{
    //    //_builderType = builderType;
    //    _builderInstance = instance;
    //}

    public List<MethodInvocation> GetInvocations() => _invocations;

    private static object GetDefault(Type type)
    {
        return type.IsValueType ? Activator.CreateInstance(type) : null;
    }
}
