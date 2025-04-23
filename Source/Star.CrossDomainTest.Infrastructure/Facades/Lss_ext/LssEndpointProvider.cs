namespace Star.CrossDomainTest.Infrastructure.Facades.Lss_ext;

public class LssEndpointProvider : EndpointProviderBase, ILssEndpointProvider
{
    protected override string ApplicationName => "lss";
}