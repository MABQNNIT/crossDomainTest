namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerindsats_ext
{
    public class BorgerindsatsEndpointProvider : IBorgerindsatsEndpointProvider
    {
        private readonly IContainerEnvironment _environment;

        public BorgerindsatsEndpointProvider(IContainerEnvironment environment)
        {
            _environment = environment;
        }

        public string GetEndpoint() => $"https://localhost:{_environment!.ApiGateway!.WebApi!.GetMappedPublicPort(443)}/api/borgerindsats/";
    }
}