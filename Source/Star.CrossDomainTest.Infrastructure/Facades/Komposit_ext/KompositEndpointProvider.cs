using Star.CrossDomainTest.Infrastructure.Facades.Komposit;

namespace Star.CrossDomainTest.Infrastructure.Facades.Komposit_ext
{
    public class KompositEndpointProvider : EndpointProviderBase, IKompositEndpointProvider
    {
        protected override string ApplicationName => "komposit";
    }
}