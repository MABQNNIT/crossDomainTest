using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;

namespace Star.CrossDomainTest.TestDataBuilder.BuilderInvocation
{
    public interface IBuilderInvoker
    {
        Task<TestPerson> Invoke(IEnumerable<BuilderMethodInvocation> methodsCalls, IContainerEnvironment environment);
    }
}