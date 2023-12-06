using Star.Foundation.TestFramework.Authorization;

namespace Star.CrossDomainTest.Infrastructure.Facades.Eventbroker.Publisher;

public class SecurityContextProvider : ISecurityContextProvider
{
    public ISecurityContext GetSecurityContext()
    {
        return new TestDataSecurityContext();
    }
}