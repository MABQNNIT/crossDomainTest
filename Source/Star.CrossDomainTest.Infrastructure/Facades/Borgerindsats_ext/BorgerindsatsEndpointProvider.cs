namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerindsats_ext
{
    public class BorgerindsatsEndpointProvider : EndpointProviderBase, IBorgerindsatsEndpointProvider
    {
        private readonly IContainerEnvironment _environment;

        public BorgerindsatsEndpointProvider(IContainerEnvironment environment)
        {
            _environment = environment;
        }

        protected override string EndpointSuffix => "borgerindsats";
    }
}