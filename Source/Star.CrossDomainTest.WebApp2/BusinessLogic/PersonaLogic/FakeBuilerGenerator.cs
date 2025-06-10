using Castle.DynamicProxy;

namespace Star.CrossDomainTest.WebApp2.BusinessLogic.PersonaLogic;

public static class FakeBuilerGenerator
{
    private static readonly ProxyGenerator _generator = new();

    public static IMockWithInvocations<T> Generate<T>() where T : class
    {
        var interceptor = new InvocationLoggerInterceptor<T>();
        T proxy = _generator.CreateInterfaceProxyWithoutTarget<T>(interceptor);
        interceptor.SetBuilderInstance(proxy);

        return new MockWithInvocations<T>(proxy, interceptor);
    }

    private class MockWithInvocations<T> : IMockWithInvocations<T> where T : class
    {
        private readonly InvocationLoggerInterceptor<T> _interceptor;

        public MockWithInvocations(T proxy, InvocationLoggerInterceptor<T> interceptor)
        {
            Instance = proxy;
            _interceptor = interceptor;
        }

        public T Instance { get; }

        public List<MethodInvocation> GetMethodInvocations() => _interceptor.GetInvocations();
    }
}
