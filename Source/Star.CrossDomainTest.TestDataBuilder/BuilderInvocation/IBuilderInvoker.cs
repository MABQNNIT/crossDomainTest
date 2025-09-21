using Star.CrossDomainTest.Common;
using Star.CrossDomainTest.Common.Helpers.Container;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;

namespace Star.CrossDomainTest.TestDataBuilder.BuilderInvocation
{
    public interface IBuilderInvoker
    {
        event EventHandler<TestPersonCreatorStartedEventArgs>? TestPersonCreatorStarted;
        event EventHandler<TestPersonCreatorCompletedEventArgs>? TestPersonCreatorCompleted;

        Task<TestPerson> Invoke(IEnumerable<BuilderMethodInvocation> methodsCalls, IContainerEnvironment environment, DateTime expiryDateTime, ISecurityContext securityContext, CancellationToken cancellationToken);
    }
}