namespace Star.CrossDomainTest.Infrastructure.Facades.Eventbroker;

public class EventBrokerImpersonatedTestContext : IImpersonatedTestContext
{
    public ISecurityContext SecurityContext { get; }

    public EventBrokerImpersonatedTestContext(ISecurityContext securityContext)
    {
        SecurityContext = securityContext;
    }
}