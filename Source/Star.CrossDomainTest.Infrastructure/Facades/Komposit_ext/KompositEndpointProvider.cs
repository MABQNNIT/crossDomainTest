using Star.CrossDomainTest.Infrastructure.Facades.Komposit;

namespace Star.CrossDomainTest.Infrastructure.Facades.Komposit_ext
{
    public class KompositEndpointProvider : IKompositEndpointProvider
    {
        private readonly IContainerEnvironment _environment;

        public KompositEndpointProvider(IContainerEnvironment environment)
        {
            _environment = environment;
        }
        public string GetEndpoint() => $"https://localhost:{_environment!.ApiGateway!.WebApi!.GetMappedPublicPort(443)}/api/komposit/";
    }
}