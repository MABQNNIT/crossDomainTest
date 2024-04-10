using Star.CrossDomainTest.Infrastructure.Facades.EksterneData;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksterneData_ext
{
    public class EksterneDataEndpointProvider : IEksterneDataEndpointProvider
    {
        private readonly IContainerEnvironment _environment;

        public EksterneDataEndpointProvider(IContainerEnvironment environment)
        {
            _environment = environment;
        }
        //public string GetEndpoint() => $"https://localhost:{_environment!.EksterneData!.WebApi!.GetMappedPublicPort(443)}/";
        public string GetEndpoint() => $"http://localhost:{_environment!.ApiGateway!.WebApi!.GetMappedPublicPort(443)}/api/eksternedata/";
    }
}
