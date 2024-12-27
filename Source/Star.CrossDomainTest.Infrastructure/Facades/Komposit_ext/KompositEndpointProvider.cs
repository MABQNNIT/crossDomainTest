using Star.CrossDomainTest.Infrastructure.Facades.Komposit;

namespace Star.CrossDomainTest.Infrastructure.Facades.Komposit_ext
{
    public class KompositEndpointProvider : EndpointProviderBase, IKompositEndpointProvider
    {
        private readonly IContainerEnvironment _environment;

        public KompositEndpointProvider(IContainerEnvironment environment)
        {
            _environment = environment;
        }

        protected override string EndpointSuffix => "komposit";
    }
}