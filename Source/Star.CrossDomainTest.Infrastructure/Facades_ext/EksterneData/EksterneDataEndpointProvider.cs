namespace Star.CrossDomainTest.Infrastructure.Facades.EksterneData
{
    public class EksterneDataEndpointProvider : IEksterneDataEndpointProvider
    {
        private readonly IContainerEnvironment _environment;

        public EksterneDataEndpointProvider(IContainerEnvironment environment)
        {
            _environment = environment;
        }
        public string GetEndpoint() => $"https://localhost:{_environment!.EksterneData!.WebApi!.GetMappedPublicPort(443)}/";
    }
}
