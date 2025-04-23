using Star.CrossDomainTest.Infrastructure.Facades.EksterneData;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksterneData_ext
{
    public class EksterneDataEndpointProvider : EndpointProviderBase, IEksterneDataEndpointProvider
    {
        protected override string ApplicationName => "eksternedata";
    }
}
