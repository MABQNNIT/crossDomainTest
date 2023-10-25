using Castle.DynamicProxy;
using Star.Foundation.CrossDomainTestFramework;
using IInterceptor = Castle.DynamicProxy.IInterceptor;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch;

public class NullBuilderFactory
{
    public static T Create<T>() where T : class, ITestPersonCreator
    {
        ProxyGenerator generator = new ProxyGenerator();
        return generator.CreateInterfaceProxyWithoutTarget<T>(new Interceptor<T>());
    }

    private class Interceptor<T> : IInterceptor
    {
        public void Intercept(IInvocation invocation)
        {
            if (invocation.Method.ReturnType == typeof(T))
            {
                invocation.ReturnValue = invocation.Proxy;
            }

            if (invocation.Method == typeof(ITestPersonCreator).GetMethod("Create"))
            {
                invocation.ReturnValue = Task.CompletedTask;
            }
        }
    }
}
