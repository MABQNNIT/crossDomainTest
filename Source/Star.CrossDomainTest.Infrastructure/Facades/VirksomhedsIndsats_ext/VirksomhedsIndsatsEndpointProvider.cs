namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats_ext
{
    public class VirksomhedsIndsatsEndpointProvider : EndpointProviderBase, IVirksomhedsIndsatsEndpointProvider
    {
        private readonly IContainerEnvironment _environment;

        public VirksomhedsIndsatsEndpointProvider(IContainerEnvironment environment)
        {
            _environment = environment;
        }

        protected override string EndpointSuffix => "virksomhedsindsats";
    }
}