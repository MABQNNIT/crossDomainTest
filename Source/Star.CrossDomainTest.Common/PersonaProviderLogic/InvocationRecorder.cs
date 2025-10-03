using Castle.DynamicProxy;

namespace Star.CrossDomainTest.Common.PersonaProviderLogic;

internal static class InvocationRecorder
{
    private static readonly ProxyGenerator _generator = new();

    public static T Create<T>(T? realImplementation, List<MethodInvocation> invocations) where T : class
    {
        var interceptor = new InvocationLoggerInterceptor<T>(realImplementation, invocations);
        T proxy = _generator.CreateInterfaceProxyWithoutTarget<T>(interceptor);
        interceptor.SetBuilderInstance(proxy);
        return proxy;
    }
}
