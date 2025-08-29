using Star.CrossDomainTest.Common.Helpers.Container;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;

namespace Star.CrossDomainTest.TestDataBuilder.BuilderInvocation
{
    public interface IBuilderInvoker
    {
        Task<TestPerson> Invoke(IEnumerable<BuilderMethodInvocation> methodsCalls, IContainerEnvironment environment);
    }
}