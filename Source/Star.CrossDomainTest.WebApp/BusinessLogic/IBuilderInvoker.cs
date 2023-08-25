using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.CrossDomainTest.WebApp.DomainModel;

namespace Star.CrossDomainTest.WebApp.BusinessLogic
{
    public interface IBuilderInvoker
    {
        Task<TestPerson> Invoke(IEnumerable<MethodCall> methodsCalls, IContainerEnvironmentBuilder environment);
    }
}