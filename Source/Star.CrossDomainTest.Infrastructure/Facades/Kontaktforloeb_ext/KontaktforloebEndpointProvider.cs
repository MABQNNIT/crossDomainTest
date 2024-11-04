namespace Star.CrossDomainTest.Infrastructure.Facades.Kontaktforloeb_ext
{
    public class KontaktforloebEndpointProvider : IKontaktforloebEndpointProvider
    {
        private readonly IContainerEnvironment _environment;

        public KontaktforloebEndpointProvider(IContainerEnvironment environment)
        {
            _environment = environment;
        }
        public string GetEndpoint() => $"https://localhost:{_environment!.ApiGateway!.WebApi!.GetMappedPublicPort(443)}/api/kontaktforloeb/";
    }
}