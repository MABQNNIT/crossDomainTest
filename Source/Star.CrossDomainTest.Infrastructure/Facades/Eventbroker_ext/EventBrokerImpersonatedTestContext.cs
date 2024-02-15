using Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;

namespace Star.CrossDomainTest.Infrastructure.Facades.Eventbroker_ext;

public class EventBrokerImpersonatedTestContext : IImpersonatedTestContext
{
    public ISecurityContext SecurityContext { get; }

    public EventBrokerImpersonatedTestContext(ISecurityContext securityContext)
    {
        SecurityContext = securityContext;
    }
}