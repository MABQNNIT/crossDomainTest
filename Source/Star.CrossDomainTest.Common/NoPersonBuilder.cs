using Star.CrossDomainTest.Common.Helpers.Container;
using Star.Foundation.Framework.Logging.Audit;
using Star.Foundation.Framework.Security;
using TestPerson = Star.CrossDomainTest.Common.Helpers.TestUtils.TestPerson;

namespace Star.CrossDomainTest.Common;

internal class NoPersonBuilder : CrossDomainTestPersonBuilder
{
    private readonly string _cpr;

    public NoPersonBuilder(string cpr)
    {
        _cpr = cpr;
    }

    public override Task<TestPerson> Build(IContainerEnvironment containerEnvironment, ISecurityContext securityContext, DateTime expiryDateTime, IAuditLogger auditLogger, CancellationToken cancellationToken)
    {
        return Task.FromResult(new TestPerson(_cpr, null, null));
    }
}
