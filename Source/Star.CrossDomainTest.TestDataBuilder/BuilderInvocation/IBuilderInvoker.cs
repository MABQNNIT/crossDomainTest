using Star.CrossDomainTest.Common;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.CrossDomainTest.Common.PersonaProviderLogic;
using Star.Foundation.Framework.Security;

namespace Star.CrossDomainTest.TestDataBuilder.BuilderInvocation
{
    public interface IBuilderInvoker
    {
        event EventHandler<TestPersonCreatorStartedEventArgs>? TestPersonCreatorStarted;
        event EventHandler<TestPersonCreatorCompletedEventArgs>? TestPersonCreatorCompleted;

        IEnumerable<StarApplication> GetActiveApplications();
        Task<TestPerson> Invoke(IEnumerable<BuilderInstruction> builderInstructions, DateTime expiryDateTime, ISecurityContext securityContext, CancellationToken cancellationToken);
    }
}