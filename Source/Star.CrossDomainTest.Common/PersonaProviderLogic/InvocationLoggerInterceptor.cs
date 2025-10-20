using Castle.DynamicProxy;
using Star.Foundation.CrossDomainTestFramework;
using Star.Foundation.Framework.Extensions;
using System.Reflection;

namespace Star.CrossDomainTest.Common.PersonaProviderLogic;

internal class InvocationLoggerInterceptor<T> : IInterceptor where T : class
{
    private readonly List<MethodInvocation> _invocations;
    private readonly T? _implementation;
    private T? _builderInstance = null;

    public InvocationLoggerInterceptor(T? implementation, List<MethodInvocation> invocations)
    {
        _implementation = implementation;
        _invocations = invocations;
    }

    public void Intercept(IInvocation invocation)
    {
        object? result = null;
        if (_implementation is not null)
        {
            var implementedMethod = typeof(T).GetMethods().Single(x => x == invocation.Method);
            result = implementedMethod.Invoke(_implementation, invocation.Arguments);
        }

        if (invocation.Method.Name == "Build")
        {
            invocation.ReturnValue = result;
            return;
        }
        else
        {
            if (invocation.Method.ReturnType == typeof(T) || IsSubbuilderAction(invocation.Method))
            {
                _invocations.Add(new MethodInvocation
                {
                    Method = invocation.Method,
                    Arguments = invocation.Arguments
                });

                invocation.ReturnValue = _builderInstance;
                return;
            }
        }
    }

    public void SetBuilderInstance(T instance)
    {
        _builderInstance = instance;
    }

    private static bool IsSubbuilderAction(MethodInfo method)
    {
        var parameters = method.GetParameters();
        if (parameters.Length != 1)
        {
            return false;
        }

        var parameter = parameters[0];

        if (parameter.ParameterType.IsGenericType && parameter.ParameterType.GetGenericTypeDefinition() == typeof(Action<>))
        {
            if (parameter.ParameterType.GetGenericArguments()[0].Implements<ITestPersonCreator>())
            {
                return true;
            }
        }

        return false;
    }
}
