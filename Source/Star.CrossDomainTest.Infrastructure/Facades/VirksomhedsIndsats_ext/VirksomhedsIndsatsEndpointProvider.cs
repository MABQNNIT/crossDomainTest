namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats_ext
{
    public class VirksomhedsIndsatsEndpointProvider : IVirksomhedsIndsatsEndpointProvider
    {
        private readonly IContainerEnvironment _environment;

        public VirksomhedsIndsatsEndpointProvider(IContainerEnvironment environment)
        {
            _environment = environment;
        }

        public string GetEndpoint() => $"https://localhost:{_environment!.ApiGateway!.WebApi!.GetMappedPublicPort(443)}/api/virksomhedsindsats/";
    }
}