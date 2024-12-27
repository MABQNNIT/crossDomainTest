using Star.CrossDomainTest.Infrastructure.Facades.EksterneData;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksterneData_ext
{
    public class EksterneDataEndpointProvider : EndpointProviderBase, IEksterneDataEndpointProvider
    {
        private readonly IContainerEnvironment _environment;

        public EksterneDataEndpointProvider(IContainerEnvironment environment)
        {
            _environment = environment;
        }

        protected override string EndpointSuffix => "eksternedata";
    }
}
